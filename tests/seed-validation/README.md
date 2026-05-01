# tests/seed-validation

Pure-Node validator for `seed/*.json`. No npm install — uses Node 20+ ESM and
built-in modules only.

## Run

```sh
node tests/seed-validation/validate.mjs
```

Exit 0 = pass (warnings allowed). Exit 1 = at least one hard error.

## What it checks

**Schema shape (errors):**
- IDs are well-formed UUIDs (where the schema requires UUIDs).
- Enum values (alignment, race, class, deity domain, equipment slot, item
  category, ability action cost, ability effect kind, rarity) match
  `schemas/types.ts`.
- Numeric ranges (loyalty in `[0, 100]`, weight ≥ 0, etc.).
- Required fields are present.
- No duplicate IDs.

**Cross-references (errors):**
- Every deity's `passiveBoonId` and `signatureBoonId` resolves to an entry in
  `seed/abilities.json`.
- Every deity's `rivalDeityIds` resolve to deities.
- Every companion's `deityId` resolves to a deity.

**Soft signals (warnings only — do not fail the run):**
- One-sided rivalries (deity A lists B as rival, B does not reciprocate).
- Items in the `quest` or `currency` category with non-zero weight.
- `ItemCategory` enum values declared in `types.ts` but unused by any seed item.

## Why this exists

Hand-authored JSON drifts from `types.ts` constantly. Catching it once during
P0 is fine; catching it ten releases later is expensive. This script is the
seed-side companion to whatever ADR eventually replaces the placeholder
pantheon (PRD §23).

## When to update

If you change `schemas/types.ts`, also update the enum sets at the top of
`validate.mjs` to match. The validator is intentionally independent (no zod /
no codegen) so the sync is a manual two-line edit, not a build-tool rebuild.
