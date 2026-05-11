# ADR-0007: Isometric perspective throughout (revising PRD §10.3)

- **Status:** accepted
- **Date:** 2026-05-01
- **Authors:** Claude Code (with Harrison; visual-direction reference: Top Heroes: Kingdom Saga)
- **Touches PRD §:** 10.3, 16.1, 16.4
- **Related Open Question:** none

## Context

PRD §10.3 / §16.1 originally specified **top-down camera for the overworld with isometric camera engaging on entering buildings**. That was a defensible default but hadn't been pressure-tested against a concrete art reference.

Harrison shared seven screenshots of *Top Heroes: Kingdom Saga* (mobile RPG) as the visual direction he wants Aetheria to be "similar to, not copy." Common style markers across all seven:

- **Single isometric perspective everywhere** — outdoor courtyards, dungeon interiors, tavern interiors, ruined temples, walled towns, bridges over lava — all at the same ~30° isometric tilt.
- **2D-isometric tile rendering** (not 3D): floor tiles are diamond-shaped sprites, walls are 3/4-view sprites with a visible front face + side face, character sprites are front-facing 3/4-view that move on the isometric plane.
- **HD pixel art**, character ~10% of vertical screen, dense environmental detail.
- **Character always centered** with camera following.

The PRD's "top-down with isometric interiors" model would require **two separate art pipelines** (top-down sprite sheets for the overworld + isometric sprite sheets for interiors) and an awkward visual transition every time the player enters a building. A single isometric pipeline is:

- Cheaper (one art style, one pipeline).
- More consistent (no visual seam at building entrances).
- Better suited to the dense-environment-detail mobile-RPG genre Top Heroes occupies.

## Decision

**Isometric throughout.** The overworld, settlements, buildings, dungeons, and combat all use a single 2D-isometric perspective. There is no top-down / isometric switch.

- Unity Tilemap with **isometric cell layout** for the world ground.
- Sprites positioned in world space with **Custom-Axis Sort (Y descending)** so back-row sprites draw first and the player's character occludes them naturally.
- **PixelPerfectCamera** to keep pixels crisp on movement.
- Character sprite faces the camera (3/4-view), with directional variants (N, S, E, W or 8-directional) when art lands.

PRD §10.3 / §16.1 are superseded by this ADR on the perspective question.

## Options considered

### Option A — Original PRD spec: top-down overworld + isometric interiors

- **Pro:** matches the original PRD; clean separation between "moving around the world" and "engaging with a place."
- **Con:** two art pipelines, two animation systems, awkward visual transitions, doesn't match the mobile-RPG genre Harrison is targeting.

### Option B — Top-down throughout (Stardew Valley / Hades style)

- **Pro:** simple, well-understood; single pipeline.
- **Con:** doesn't match the visual reference Harrison provided. Top-down doesn't render building interiors / vertical structures the same way.

### Option C — Isometric throughout `[chosen]`

- **Pro:** matches the Top Heroes visual reference; single pipeline; cleaner pipeline; Unity has first-class isometric Tilemap support.
- **Pro:** characters can occlude/be-occluded by environment naturally via Y-sort.
- **Con:** **deviates from PRD §10.3 / §16.1** — requires this ADR and a brief content update.
- **Con:** isometric movement controls (WASD vs diagonal-axis WASD) need a deliberate decision later.

## Chosen option and rationale

**Option C.** The visual direction Harrison locked in (Top Heroes-adjacent) is intrinsically isometric. Trying to preserve the PRD's two-perspective model would either force the art reference to bend or force the engine to bend. Better to update the PRD via this ADR.

## Consequences

- **Positive:**
  - One art pipeline. Contractor brief becomes much cleaner ("HD pixel art, isometric, Top Heroes-adjacent").
  - One animation pipeline. Sprite sheets are organized by direction × action.
  - Y-sort handles depth ordering without per-frame manual sorting.
  - Unity Tilemap's isometric mode is first-class, well-documented, mobile-tested.
- **Negative / costs:**
  - PRD §10.3 / §16.1 are now stale. Either update PRD.pdf in a future revision, or rely on this ADR as the authoritative source per CLAUDE.md's source-of-truth hierarchy (ADRs > PRD).
  - `docs/CONTENT/stonecradle.md` art-direction section was written assuming Pillars-of-Eternity-style painted parallax. Needs rewrite for HD pixel art isometric. Tracked as a follow-up in TASKS.md.
  - Isometric input controls need explicit handling: pressing "Right" in screen space corresponds to (+1, -1) in tile space, not (+1, 0). Current PlayerController ignores this — works for the smoke test but needs an isometric-input mode before TASK-0102.
  - Combat grid (TASK-0005) was specified as 8×6 cells. In isometric, "cells" are diamond-shaped — same logical grid, different rendering. No spec change needed; rendering math changes.
- **What we'll watch for:**
  - Y-sort edge cases (e.g., a tall character standing in front of a tall wall — they should occlude correctly; if not, tweak sprite pivots).
  - Mobile touch input on isometric tiles — tap-to-move needs screen-to-isometric coordinate inversion. Trivial math but easy to get wrong.
  - Performance: Unity Tilemap with thousands of tiles is fine on mobile, but very dense scenes (Top Heroes-level detail) may need tile chunking / culling.

## Implementation notes

- **SceneBootstrap rebuild (this session)**: replace the procedural side-view sky / mountains / building-rectangles with an isometric Tilemap of procedural diamond floor tiles + 3/4-view procedural building "boxes." Keep all gameplay scripts (PlayerController, NPC, PlayerInteraction, DialoguePanel, SaveRepository) unchanged — they're perspective-agnostic.
- **PixelPerfectCamera**: add via `UnityEngine.U2D.PixelPerfectCamera`. Default config: assetsPPU = 32, refResolution = 480×270 (4× upscale to 1920×1080 phone landscape).
- **Sort axis**: set `GraphicsSettings.transparencySortMode = Custom`, `transparencySortAxis = (0, 1, 0)` so sprites sort by Y descending.
- **Isometric cell**: Unity Grid component, cellLayout = Isometric, cellSize = (1, 0.5, 1) (standard 2:1 isometric ratio).
- **Stonecradle brief update** queued: art-direction section rewrites from "Pillars-of-Eternity painted parallax" to "Top Heroes-adjacent HD pixel art isometric."

## References

- ADR-0001 — Record architecture decisions.
- ADR-0005 — Introduce staging directory (similar layout-affecting ADR).
- PRD §10.3, §16.1 — perspective spec being superseded.
- `docs/CONTENT/stonecradle.md` — art-direction section needs follow-up rewrite.
- Visual reference: Top Heroes: Kingdom Saga (mobile RPG); seven screenshots reviewed 2026-05-01.
