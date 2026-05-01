# REPO_LAYOUT.md — prescribed directory structure

This is the canonical file/directory layout. Deviations require an ADR.

## Top level

```
aetheria-reborn/
├── CLAUDE.md                   Read every session. AI operating instructions.
├── README.md                   Human-readable project intro.
├── client/                     Unity 2022 project.
├── server/                     v2.0 backend. Do not create until P6.
├── schemas/                    Shared types and DDL.
├── seed/                       Bootstrap content (deities, items, abilities).
├── docs/                       PRD, ADRs, task graph, this file.
├── tests/                      Cross-cutting integration tests.
└── .github/workflows/          CI (added in P1).
```

## Inside `client/Assets/Scripts/`

Each top-level folder corresponds to a system in the PRD. Files inside are small (≤ 200 lines), single-purpose, and live next to their tests.

```
client/Assets/Scripts/
├── Combat/
│   ├── CombatGrid.cs              Grid representation, tile state.
│   ├── CombatGridTests.cs
│   ├── TurnResolver.cs            Initiative + per-turn lifecycle.
│   ├── TurnResolverTests.cs
│   ├── AbilityEvaluator.cs        Damage, status, area math.
│   ├── AbilityEvaluatorTests.cs
│   └── AI/
│       ├── EnemyAI.cs             Heuristic action selection.
│       └── ...
├── Quest/
│   ├── QuestEngine.cs             Single-engine for all quest types.
│   ├── QuestState.cs              Persisted state + transitions.
│   └── QuestEngineTests.cs
├── Economy/
│   ├── PriceTier.cs               Glut/Surplus/Normal/Shortage/Scarcity enum + transitions.
│   ├── MarketState.cs             Per-region, per-good state.
│   ├── MarketStateTests.cs
│   └── ...
├── Deity/
│   ├── DeityCatalog.cs            Loads from seed/deities.json.
│   ├── FavorAccountant.cs         Adjusts favor; emits domain events.
│   ├── ChosenStatus.cs            Promotion logic; resurrection charges.
│   └── FavorAccountantTests.cs
├── Inventory/
│   ├── Equipment.cs               Slot-based equipped gear.
│   ├── CarriedInventory.cs        Weight-based inventory.
│   ├── EncumbranceCalculator.cs   Pure function: stats + bags → cap.
│   └── EncumbranceCalculatorTests.cs
├── Save/
│   ├── SaveRepository.cs          Single entry point for all state mutations.
│   ├── CloudSync.cs               Firebase sync; opaque blob.
│   └── SaveRepositoryTests.cs
├── World/
│   ├── Region.cs
│   ├── Settlement.cs
│   ├── Threat.cs                  v1.0: scripted; v2.0: simulated.
│   └── ...
├── Reputation/
│   ├── FactionReputation.cs       [-100, +100] scalars.
│   ├── Notoriety.cs               [0, 100] scalar.
│   └── ...
└── UI/
    ├── ContextualHud.cs           Buttons appear when relevant.
    ├── DialogueScreen.cs
    ├── MarketScreen.cs
    └── ...
```

## Inside `schemas/`

Two files. The TypeScript file is the canonical type source — everything else is generated or hand-mirrored from it.

```
schemas/
├── types.ts          Single source of shared shapes. Used by tooling, BFF (v2.0), and seed validation.
└── schema.sql        Postgres DDL for v2.0. Mirrors types.ts where applicable.
```

When the C# code needs a type that exists in `types.ts`, hand-mirror it in `client/Assets/Scripts/Shared/` and add a comment linking back to `types.ts`. Do not let the two drift.

## Inside `seed/`

JSON, hand-authored placeholder content. All seed files validate against shapes in `schemas/types.ts`.

```
seed/
├── deities.json       6–9 deities with domains, alignments, rivalries.
├── items.json         Weapons, armor, consumables, quest items, magical bags.
├── abilities.json     7–8 abilities each for Fighter and Spell Caster.
└── companions.json    2 v1.0 companions with deity alignments.
```

Seed data is loaded at game start by `DeityCatalog`, `ItemCatalog`, `AbilityCatalog`, and `CompanionRoster`.

## Inside `docs/`

```
docs/
├── PRD.pdf                       Design & engineering source of truth.
├── REPO_LAYOUT.md                This file.
├── TASKS.md                      Task graph and acceptance criteria.
├── WORLD_BIBLE.md                Living world canon. See ADR-0002.
├── CONTENT/                      Per-topic content briefs. See ADR-0003.
│   └── <topic>.md                One brief per scene / NPC / quest / system.
└── ADR/
    ├── 0000-template.md          Copy this to start a new ADR.
    ├── 0001-record-architecture-decisions.md
    ├── 0002-introduce-world-bible.md
    ├── 0003-introduce-content-directory.md
    ├── 0004-cosmology.md
    └── 0005-introduce-staging-directory.md
```

`docs/CONTENT/` naming convention: short kebab-case nouns
(`stonecradle.md`, `player-origins.md`, `act1-arc.md`). No subdirectories
until ≥10 files.

## Inside `server/` (v2.0; do not create until P6)

```
server/
├── bff/                          NestJS TypeScript.
├── services/
│   ├── player/                   Go.
│   ├── quest/                    Go.
│   ├── combat/                   Go.
│   ├── economy/                  Go.
│   └── simulation/               Go. The world-sim worker.
└── proto/                        gRPC schemas.
```
