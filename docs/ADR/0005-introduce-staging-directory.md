# ADR-0005: Introduce `staging/` directory for pre-Unity scaffolding

- **Status:** accepted
- **Date:** 2026-04-30
- **Authors:** Claude Code (with Harrison)
- **Touches PRD §:** 17.1
- **Related Open Question:** none

## Context

TASK-0002 (Unity 2022 LTS bootstrap) requires a manual GUI install of Unity Hub + creation of the `client/` Unity project — Claude Code can't do either from a CLI session. While Harrison runs that install, there's a window where Claude Code can usefully prepare:

- C# scripts that drop into `client/Assets/Scripts/`
- The Unity-standard `.gitignore`
- A "smoke test" `SceneBootstrap` that programmatically builds a placeholder scene so Harrison sees pixels on screen with zero Editor scene-graph fiddling

These files cannot land in `client/` because `client/` doesn't exist yet (Unity Hub creates it). They don't fit `docs/`, `schemas/`, or `seed/`. CLAUDE.md prohibits creating directories outside the prescribed layout without an ADR.

## Decision

Introduce `staging/` as a temporary scaffolding directory at the repo root. Files here are pre-built Unity assets (C# scripts, `.gitignore`, etc.) waiting for `client/` to exist. Once Harrison completes TASK-0002 and `client/Assets/` exists, staged files are merged into `client/` via `rsync` and **`staging/` is deleted in the same PR**.

`staging/` is **not a long-lived directory.** It exists for the duration of the Unity-bootstrap window only. Once `client/` is on disk, the directory's purpose is complete.

## Options considered

### Option A — `staging/` directory, deleted after first Unity merge `[chosen]`

- **Pro:** clean separation; staged files have a clear home; `rsync` merge is one command.
- **Pro:** if Harrison doesn't get to Unity for a week, scaffolding doesn't drift into the wrong place.
- **Con:** introduces a directory the layout will eventually not contain.

### Option B — Drop scripts directly into `client/Assets/Scripts/` before `client/` exists

- **Pro:** no new directory.
- **Con:** Unity Hub may refuse to create the project into a non-empty directory. The TASKS.md TASK-0002 manual-bootstrap notes flag this exact risk ("If Unity Hub refuses to create into a non-existent path...").
- **Con:** without `ProjectSettings/`, `Packages/manifest.json`, etc., the scripts can't compile or be referenced — they're orphaned text.

### Option C — Inline the scaffolding in this ADR / TASKS.md

- **Pro:** no new directory; scaffolding documented inline.
- **Con:** Harrison would have to copy-paste C# from markdown into Unity, defeating the "drop in and go" goal.
- **Con:** ADRs are decision records, not code repos.

## Chosen option and rationale

**Option A.** `staging/` is the right temporary home for scaffolding that has nowhere else to live until Unity is bootstrapped. The directory is explicitly transient: it gets merged and deleted as part of the TASK-0002 closure work.

## Consequences

- **Positive:** Harrison's path from "Unity opened" to "moving character on screen" drops to ~5 minutes after Unity Hub install completes. No code typed during that window.
- **Negative:** another directory at the repo root, briefly. If staging hangs around past TASK-0002 closure, that's a process bug — flag it in review.
- **What we'll watch for:** if `staging/` is still on disk after TASK-0002 is marked done, that's a merge-and-delete miss. Same applies for any future use of this pattern (which should be rare — it exists only because Unity install is GUI-bound).

## Implementation notes

- `staging/README.md` documents the merge process step-by-step.
- The Unity-side gitignore lives at `staging/unity-gitignore.txt` (not `.gitignore`, since a top-level `.gitignore` here would accidentally apply to the whole repo before the merge).
- Closing TASK-0002 includes:
  1. `rsync -a staging/Assets/ client/Assets/`
  2. `cp staging/unity-gitignore.txt client/.gitignore`
  3. `rm -rf staging/`
  4. Delete this directory's mention from REPO_LAYOUT.md (added by this ADR).

## References

- ADR-0001 — Record architecture decisions.
- ADR-0003 — `docs/CONTENT/` directory pattern (similar layout-ADR).
- TASK-0002 — Unity bootstrap; this ADR pre-stages scaffolding for it.
- CLAUDE.md "Repository layout (prescribed)" — the rule this ADR is the documented exception to.
