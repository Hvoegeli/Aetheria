# ADR-0002: Introduce `docs/WORLD_BIBLE.md`

- **Status:** accepted
- **Date:** 2026-04-29
- **Authors:** Claude Code (with Harrison)
- **Touches PRD §:** 1, 7, 8, 11, 16, 17, 25
- **Related Open Question:** Several PRD §23 items will be tracked here as they get resolved (pantheon, antagonist, companion identities, etc.).

## Context

P0 work has begun and Harrison has started providing world-canonical answers
that the PRD does not pin down: starting region geography, village content,
tone, art and music direction, naming-convention rules, and so on. These
answers are higher in the source-of-truth hierarchy than the seed JSON or any
generated content, and they need to survive past the conversation that
produced them.

`docs/PRD.pdf` is the design source of truth but is a binary file authored
outside the repo, so we cannot edit it from Claude Code sessions. ADRs are
decision records — useful for individual decisions but the wrong shape for a
living world bible. `seed/*.json` is data, not narrative.

CLAUDE.md says any deviation from the layout in `docs/REPO_LAYOUT.md`
requires an ADR. This ADR is that document.

## Decision

Introduce `docs/WORLD_BIBLE.md` as a single living document that captures
canonical answers about the world, tone, settings, and design direction as
Harrison provides them. Update `docs/REPO_LAYOUT.md` to list it.

## Options considered

### Option A — Single `docs/WORLD_BIBLE.md` file

**Pros:**
- One place to look. Cheap to grep, cheap to read end-to-end before a session.
- No file-explosion as canon accumulates.
- Survives session resets; new Claude Code instances pick it up via CLAUDE.md.

**Cons:**
- Can grow large over time; will eventually need section trimming.
- Living docs drift if not maintained — needs a rule that Claude Code updates
  it whenever Harrison commits a new canonical answer.

### Option B — One ADR per canonical answer

**Pros:**
- Each decision has its own decision-record audit trail.
- Strict adherence to ADR-only-for-decisions discipline.

**Cons:**
- ADRs are not living documents. World canon evolves; ADRs ossify.
- Reading the world bible would mean reading 30+ ADRs in chronological order.
- Wrong shape: most of these aren't *decisions between alternatives*, they're
  declarative facts about the world.

### Option C — Append to `CLAUDE.md` directly

**Pros:**
- CLAUDE.md is already loaded into every Claude Code session. Zero retrieval cost.

**Cons:**
- CLAUDE.md is operating instructions for AI tooling, not narrative canon.
  Mixing the two makes both harder to read.
- CLAUDE.md is meant to stay short; world canon will not.

## Chosen option and rationale

**Option A.** A single `docs/WORLD_BIBLE.md` is the right shape because most
of what Harrison provides is *declarative* (the village is named Stonecradle;
combat uses miss-chance with skill-scaling) rather than a choice between
considered alternatives. The few entries that *are* choice-between-alternatives
will keep getting their own ADRs (e.g., a future pantheon ADR) and will
cross-reference the bible.

CLAUDE.md will be updated separately to instruct future sessions to load and
respect WORLD_BIBLE.md early in any task that touches world content.

## Consequences

- **Positive:** new Claude Code sessions can ramp up on world canon by reading
  one file; world answers don't get lost in chat history; PRD §23 items can
  cross-reference the bible as they are resolved.
- **Negative / costs:** the bible will grow, and Claude Code (or Harrison) is
  responsible for keeping it current. Stale entries are worse than no entries.
- **What we'll watch for:** signals the bible is decaying — entries that
  contradict the PRD, or world content shipped that doesn't appear in the
  bible. If that happens, the file isn't being maintained and we should add a
  pre-commit check or a "bible diff" task to TASKS.md.

## Implementation notes

- Create `docs/WORLD_BIBLE.md` with sections for: world & tone, branding,
  starting region & villages, player origins, combat philosophy, art
  direction, music direction, naming conventions, save & cloud, mobile build
  targets.
- Update `docs/REPO_LAYOUT.md` to list `WORLD_BIBLE.md` under `docs/`.
- Convention going forward: when Harrison commits a canonical answer in
  conversation, Claude Code adds or updates the relevant section of the bible
  and surfaces what changed.

## References

- CLAUDE.md — Source-of-truth hierarchy.
- ADR-0001 — Record architecture decisions.
- PRD §23 — Open questions whose resolutions will populate the bible.
