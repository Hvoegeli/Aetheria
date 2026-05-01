# ADR-0003: Introduce `docs/CONTENT/` directory for content briefs

- **Status:** accepted
- **Date:** 2026-04-29
- **Authors:** Claude Code (with Harrison)
- **Touches PRD §:** 10.3, 11, 16.4, 17, 25
- **Related Open Question:** none

## Context

P0 work has begun and we need a place to put per-scene and per-system content
briefs — one-pagers for contractors and contractor-equivalents (i.e.,
Harrison + AI tooling) covering art direction, NPC rosters, dialogue
intentions, and scene composition. The first concrete need is the Stonecradle
art brief (TASK-0014), and TASK-0015 (player-origin opening design) needs a
similar home.

`docs/PRD.pdf` is read-only from our perspective and the wrong granularity.
`docs/WORLD_BIBLE.md` captures *canon*, not contractor-grade scene briefs;
inlining briefs there would balloon the file. ADRs are decision records, not
art-direction documents. `seed/*.json` is structured data, not narrative.

CLAUDE.md requires an ADR for any deviation from the layout in
`docs/REPO_LAYOUT.md`. This ADR is that document.

## Decision

Introduce `docs/CONTENT/` as a directory holding per-scene, per-NPC,
per-quest, and per-system content briefs in markdown. Update REPO_LAYOUT.md
to list it.

## Options considered

### Option A — `docs/CONTENT/` directory with per-topic markdown files

**Pros:**
- Each brief is its own grep-able file; contractor handoffs are easy
  ("read this one file and start").
- Scales: dozens of briefs over P0–P3 won't bloat any single doc.
- Matches the existing per-deity/per-village vocabulary already in
  WORLD_BIBLE.md.

**Cons:**
- Adds a directory to the layout, which itself requires this ADR.
- Risks turning into a dumping ground if we don't enforce naming
  conventions.

### Option B — One mega-`docs/CONTENT.md` file

**Pros:**
- Single file. Easy to search end-to-end. No directory.

**Cons:**
- Will be 5,000+ lines by P3. Painful to scroll, painful to grep.
- Makes individual contractor handoffs awkward ("the Stonecradle brief is
  the section between line 1247 and 1503").

### Option C — Inline briefs in WORLD_BIBLE.md

**Pros:**
- One canonical doc.

**Cons:**
- Conflates *canon* (declarative facts about the world) with *briefs*
  (instructions to a contractor). They have different audiences and
  different update cadences.
- WORLD_BIBLE.md becomes unwieldy.

## Chosen option and rationale

**Option A.** Per-file briefs are the right granularity for contractor
handoff and survive the P3 doc explosion. Naming convention to enforce:
`docs/CONTENT/<topic>.md` where topic is a short kebab-case noun
(e.g., `stonecradle.md`, `player-origins.md`, `act1-arc.md`,
`tutorial.md`). No subdirectories until we have ≥10 files.

## Consequences

- **Positive:** TASK-0014, TASK-0015, and similar future tasks have a
  natural home; contractors get one-file scopes; world bible stays focused
  on canon.
- **Negative / costs:** another directory to keep tidy. If naming drifts
  we'll need a follow-up ADR.
- **What we'll watch for:** content briefs that contradict WORLD_BIBLE.md
  or PRD — those are bugs in the brief, not the bible. Briefs older than
  90 days that haven't been used for any shipped content — those should be
  archived or deleted, not left as drift.

## Implementation notes

- Create `docs/CONTENT/` (this ADR is the authorization).
- Update `docs/REPO_LAYOUT.md` to list `docs/CONTENT/` with the naming
  convention.
- Convention: each brief opens with a one-line summary, the WORLD_BIBLE.md
  cross-reference, and a `Status:` line (`draft` / `ready-for-contractor` /
  `shipped`).

## References

- ADR-0001 — Record architecture decisions.
- ADR-0002 — Introduce world bible.
- TASK-0014 — Stonecradle painted-town content brief (first user of this
  directory).
- TASK-0015 — Player-origin opening design.
