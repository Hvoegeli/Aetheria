# CLAUDE.md — Operating instructions for Claude Code on this project

This file is read at the start of every Claude Code session. Read it carefully. Follow it strictly.

---

## Project: Aetheria Reborn

A turn-based tactical RPG for Android, with a living-world MMO simulation as v2.0.
Working title only.

**v1.0 (single-player):** one starting region, two classes (Fighter, Spell Caster), one main quest arc, deity system, deep economy (single region), full reputation/notoriety, companion permadeath with divine-exception revival.

**v2.0 (announced):** living-world simulation across all players at four powerplay layers (local, regional, world, cosmic), two more classes (Ranger, Bard), multi-region cascade, async social.

The full design source of truth is `docs/PRD.pdf`. Read it before any non-trivial work.

---

## How decisions are made on this project

There are exactly two decision-makers:

1. **Harrison** (the human). Owns scope, design intent, business decisions, all open questions in PRD §23.
2. **You, Claude Code** (with Cursor). Own engineering execution within the boundaries Harrison and the PRD have set.

Anything that materially deviates from the PRD requires an ADR (`docs/ADR/`). Anything that touches an item in PRD §23 (Open Questions) requires asking Harrison. **You do not invent answers to open questions.** See `docs/TASKS.md` for the explicit task graph and the "ask Harrison" protocol.

---

## Source-of-truth hierarchy

When sources disagree, higher wins:

1. Explicit instruction from Harrison in this session.
2. `docs/ADR/` — accepted ADRs.
3. `docs/PRD.pdf` — the design and engineering source of truth.
4. `docs/WORLD_BIBLE.md` — living world canon (see ADR-0002). Overrides seed data; overridden by ADRs and the PRD.
5. `docs/TASKS.md` — sequencing and acceptance criteria for in-flight work.
6. `schemas/` and `seed/` — concrete data shapes and bootstrapped content.
7. The code currently in the repo.

If the code disagrees with the PRD, the code is wrong unless an ADR justifies it.

When working on tasks that touch world content (regions, settlements, deities, companions, NPCs, quests, tone, or branding), read `docs/WORLD_BIBLE.md` before doing the work. When Harrison commits a new canonical answer in conversation, update the bible in the same response.

---

## Tech stack (locked; deviations require an ADR)

**Client (v1.0 and v2.0):**

- Unity 2022 LTS, URP 2D Renderer.
- C# (Unity scripting).
- SQLite for local save state (via [SQLite-net](https://github.com/praeclarum/sqlite-net) or equivalent).
- Cloud save via Firebase Auth + Firebase Cloud Firestore (opaque blobs only — no game logic in the cloud at v1.0).

**Backend (v2.0 only — do not build until P6):**

- TypeScript (NestJS) for the BFF.
- Go for domain services: `player`, `quest`, `combat`, `economy`, `simulation`.
- gRPC over HTTP/2 between client–BFF and BFF–services.
- PostgreSQL 16 (per-service schemas; no cross-service joins).
- Redis for ephemeral state and rate limits.
- Kafka (or Redpanda) for the simulation event log.
- GKE or EKS, single-region cluster at v2.0 launch.

**Tooling:**

- Lint: dotnet-format (C#), eslint + prettier (TS), gofmt + golangci-lint (Go).
- Tests: Unity Test Framework (client), Vitest (TS), `go test` (Go).
- ADRs in `docs/ADR/`. Use the template in `docs/ADR/0000-template.md`.

---

## Repository layout (prescribed)

```
aetheria-reborn/
├── CLAUDE.md                       (this file)
├── README.md                       (high-level project intro)
├── client/                         (Unity 2022 project — created P0)
│   └── Assets/Scripts/
│       ├── Combat/                 (turn resolver, AI, ability evaluator)
│       ├── Quest/                  (quest engine, choice resolution)
│       ├── Economy/                (price tiers, market UI)
│       ├── Deity/                  (favor accounting, Chosen status, boons)
│       ├── Inventory/              (slots, weight, magical capacity)
│       ├── Save/                   (SQLite repository, cloud sync)
│       ├── World/                  (overworld, settlements, threats)
│       ├── Reputation/             (faction & notoriety scalars)
│       └── UI/                     (contextual HUD, screens)
├── server/                         (v2.0 backend; do not create until P6)
│   ├── bff/                        (TypeScript NestJS)
│   ├── services/{player,quest,combat,economy,simulation}/  (Go)
│   └── proto/                      (gRPC schemas)
├── schemas/
│   ├── types.ts                    (shared TypeScript types — single source)
│   └── schema.sql                  (Postgres DDL — v2.0 reference)
├── seed/
│   ├── deities.json                (placeholder pantheon)
│   ├── items.json                  (placeholder item catalog)
│   ├── abilities.json              (placeholder ability catalog)
│   └── companions.json             (placeholder companions)
├── docs/
│   ├── PRD.pdf                     (design & engineering source of truth)
│   ├── REPO_LAYOUT.md              (the prescription, in detail)
│   ├── TASKS.md                    (task graph with acceptance criteria)
│   └── ADR/
│       ├── 0000-template.md
│       └── 0001-record-architecture-decisions.md
├── tests/                          (cross-cutting / integration tests)
└── .github/workflows/              (CI — added in P1)
```

Do not create files outside this layout without an ADR.

---

## Coding standards (the short version)

**General:**

- Small, single-purpose files. Prefer 200-line files over 1000-line files.
- Public APIs: documented. Internals: descriptive names instead of comments.
- No magic numbers. Constants live in `Config/` (client) or `internal/config/` (services).
- Tests next to the code: `Foo.cs` ↔ `FooTests.cs` (client); `foo.go` ↔ `foo_test.go` (server).

**Naming:**

- C#: PascalCase for types & methods; camelCase for locals; `_` prefix for private fields (Unity convention).
- TypeScript: PascalCase for types; camelCase for everything else.
- Go: idiomatic Go conventions; package names short and lowercase.
- Postgres: snake_case for tables and columns. Plural table names (`players`, not `player`).

**Always:**

- Server-authoritative everything in v2.0. The client is a renderer.
- Save mutations through a single `SaveRepository` (client) — never write SQLite from feature code directly.
- Validate incoming data at every trust boundary (BFF, save load, JSON seed parsing).
- Use the types in `schemas/types.ts` as the single source for shared shapes; generate C# / Go from them rather than hand-writing parallel definitions.

**Never:**

- Compute combat results, loot rolls, or economy mutations on the client (in v2.0).
- Couple the BFF to a specific domain service’s internals — go through gRPC contracts.
- Bypass the deity-favor accounting service to grant a Chosen ability directly.
- Call `localStorage`, `PlayerPrefs`, or any other untyped key-value store for game state. Use the `SaveRepository`.
- Model the economy continuously. **Use discrete tiers with hysteresis.** This is the canonical anti-pattern; see PRD §14.3.

---

## Open Questions protocol (PRD §23)

When implementing a system would require resolving an item from PRD §23:

1. **Stop.** Do not implement around it with a guess.
2. Write an ADR draft in `docs/ADR/` proposing two or three options with pros/cons. Status: **proposed**.
3. Create or update a task in `docs/TASKS.md` with status `blocked: ADR-NNNN`.
4. Surface it in your response: *"I'm blocked on ADR-NNNN; here are the options."*
5. Wait for Harrison to choose. Do not implement until the ADR status is `accepted`.

This protocol is non-negotiable. Inventing pantheon names, paywall numbers, or resurrection costs in code creates downstream contamination that is expensive to undo.

---

## Commit protocol

- Conventional commits: `feat:`, `fix:`, `chore:`, `docs:`, `test:`, `refactor:`.
- One logical change per commit.
- Commit message body references the task ID from `docs/TASKS.md` and the ADR (if any).
- **Do not commit** generated assets, build outputs, `node_modules/`, or Unity Library/.
- Do not push to `main` directly. PR-based workflow even for solo dev — it forces a moment of review.

---

## When in doubt

If you're unsure whether something is in scope, **read the PRD first, then ask Harrison**. Do not synthesize answers from training data. The Forgotten Realms IP is *texture inspiration only*; do not introduce copyrighted names, characters, or places.

When you ship a chunk of work:

1. Update the relevant task in `docs/TASKS.md` to `done`.
2. Note any new follow-up tasks discovered during the work.
3. Run all relevant tests; do not declare done with red tests.
4. Surface to Harrison in plain language: what changed, what's next, what's blocked.
