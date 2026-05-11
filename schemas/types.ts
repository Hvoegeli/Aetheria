// types.ts — Aetheria Reborn shared type definitions
//
// This is the single source of truth for shapes that cross system boundaries.
// - The Unity client hand-mirrors these in C# under client/Assets/Scripts/Shared/
//   (with a comment linking back to this file).
// - The v2.0 BFF and Go services consume / generate from this file directly.
// - All seed JSON validates against these shapes at load time.
//
// When in doubt, change THIS file first, then propagate.

// ─── Identity & primitives ──────────────────────────────────────────────────

export type Uuid = string;
export type IsoDateTime = string;

export type Alignment =
  | "lawful-good"
  | "neutral-good"
  | "chaotic-good"
  | "lawful-neutral"
  | "true-neutral"
  | "chaotic-neutral"
  | "lawful-evil"
  | "neutral-evil"
  | "chaotic-evil";

export type Race =
  | "human"
  | "halfling"
  | "dwarf"
  | "elf"
  | "half-elf"
  | "tiefling"
  | "half-orc"
  | "gnome";

export type ClassId = "fighter" | "spell-caster" | "ranger" | "bard";
//                     ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ v1.0 ships fighter & spell-caster only.

export type Difficulty = "villager" | "adventurer" | "hero";

// ─── Player & character ─────────────────────────────────────────────────────

export interface Player {
  id: Uuid;
  accountId: string;             // Firebase auth UID.
  startingRegionId: Uuid;        // Set at character creation; immutable.
  alignment: Alignment;
  deityId: Uuid | null;          // null = unaligned.
  notoriety: number;             // [0, 100]
  gold: number;                  // Regional gold; v1.0 = single regional currency.
  gems: number;                  // Premium currency.
  factionTokens: Record<Uuid, number>;
  difficulty: Difficulty;
  createdAt: IsoDateTime;
}

export interface AbilityScores {
  str: number; dex: number; con: number;
  int: number; wis: number; cha: number;
}

export interface Character {
  id: Uuid;
  playerId: Uuid;
  race: Race;
  classId: ClassId;
  level: number;                 // [1, 20]
  xp: number;
  abilityScores: AbilityScores;
  inventoryId: Uuid;
  equipmentId: Uuid;
  chosenStatus: ChosenStatus | null;
}

// ─── Companions ─────────────────────────────────────────────────────────────

export interface Companion {
  id: Uuid;
  characterId: Uuid;             // Companions are characters too.
  deityId: Uuid | null;
  loyalty: number;               // [0, 100]
  alive: boolean;                // Persisted permadeath flag.
  deathEventId: Uuid | null;     // Server-stamped (v2.0) death proof.
  personalArcState: QuestId | "completed" | "not-started";
}

// ─── Party ──────────────────────────────────────────────────────────────────

export type CombatantOrigin = "hero" | "companion" | "hired" | "summoned";

export interface Combatant {
  characterId: Uuid;
  slot: 0 | 1 | 2 | 3;            // 0 = hero
  origin: CombatantOrigin;
}

export type Party = Combatant[];

// ─── Deity & faith ──────────────────────────────────────────────────────────

export type DeityDomain =
  | "trade" | "hunt" | "forge" | "justice" | "knowledge"
  | "war" | "death" | "nature" | "trickery";

export interface Deity {
  id: Uuid;
  name: string;                  // Placeholder until pantheon ADR accepted.
  domain: DeityDomain;
  alignment: Alignment;
  rivalDeityIds: Uuid[];         // Cosmic-layer rivalries (used in v2.0).
  passiveBoonId: AbilityId;      // The minor boon granted to all worshippers.
  signatureBoonId: AbilityId;    // The Chosen-only ability.
}

export interface ChosenStatus {
  deityId: Uuid;
  resurrectionCharges: number;   // 0 + earned via deity arc.
  signatureBoonId: AbilityId;
}

// ─── Inventory ──────────────────────────────────────────────────────────────

export type EquipmentSlot =
  | "head" | "chest" | "hands" | "legs" | "feet"
  | "weapon" | "off-hand" | "ring1" | "ring2" | "amulet" | "cloak";

export type ItemCategory = "weapon" | "armor" | "consumable" | "quest" | "bag" | "currency";

export interface Item {
  id: Uuid;
  itemTemplateId: Uuid;          // Catalog reference.
  template?: ItemTemplate;       // Optional inline expansion for tooling.
}

export interface ItemTemplate {
  id: Uuid;
  name: string;
  category: ItemCategory;
  weight: number;                // 0 for currency and quest items.
  slot: EquipmentSlot | null;    // Non-null for equipment-eligible items.
  capacityBonus: number;         // Non-zero for magical bags.
  rarity: "common" | "uncommon" | "rare" | "epic" | "legendary";
}

export interface Equipment {
  id: Uuid;
  slots: Partial<Record<EquipmentSlot, Uuid>>; // Item id per slot.
}

export interface Inventory {
  id: Uuid;
  carried: Uuid[];               // Item ids in carried bucket.
  questItems: Uuid[];            // Hidden, uncapped.
  capacity: number;              // base + STR + bag bonuses, recomputed on change.
}

// ─── Abilities ──────────────────────────────────────────────────────────────

export type AbilityId = string;  // Stable, human-readable id (e.g., "fighter.power-strike").

export interface Ability {
  id: AbilityId;
  classId: ClassId | "any";
  name: string;
  actionCost: "move" | "action" | "bonus" | "reaction";
  range: number;                 // 0 = self
  description: string;
  effect: AbilityEffect;
}

export type AbilityEffect =
  | { kind: "damage"; amount: number; damageType: string }
  | { kind: "heal";   amount: number }
  | { kind: "buff";   stat: keyof AbilityScores | "ac"; magnitude: number; durationTurns: number }
  | { kind: "debuff"; stat: keyof AbilityScores | "ac"; magnitude: number; durationTurns: number }
  | { kind: "movement"; tilesGranted: number }
  | { kind: "status"; statusId: string; durationTurns: number };

// ─── Quests ─────────────────────────────────────────────────────────────────

export type QuestId = string;

export type QuestKind = "main" | "side" | "bounty" | "world" | "achievement";

// Catalog (definition) — authored content loaded from seed/quests.json.
// Player progress against a quest lives in PlayerQuestState (below).

export interface Quest {
  id: QuestId;
  kind: QuestKind;
  title: string;
  description: string;
  giverId?: string;             // npc id that offers the quest
  stages: QuestStage[];
  rewards?: QuestReward;
  onComplete?: QuestEvent[];
  prerequisiteQuestIds?: QuestId[];
  lockedByQuestIds?: QuestId[];   // mutually-exclusive: if any are Active/Completed, this quest is unavailable
  // Legacy fields (still referenced by Player.quests pre-engine; keep optional
  // for back-compat — engine writes go to PlayerQuestState instead).
  state?: QuestState;
  choices?: QuestChoice[];
  favorRewards?: Record<Uuid, number>;
  reputationRewards?: Record<Uuid, number>;
}

export type QuestObjectiveKind = "talk" | "enter-zone" | "pickup" | "kill" | "deliver";

export interface QuestObjective {
  kind: QuestObjectiveKind;
  description: string;
  npcId?: string;
  zoneId?: string;
  itemId?: ItemId;
  count?: number;
}

export interface QuestStage {
  id: string;
  description: string;
  objective: QuestObjective;
}

export interface QuestReward {
  gold?: number;
  items?: { itemId: ItemId; quantity: number }[];
  favorDeltas?: Record<Uuid, number>;
  repDeltas?: Record<Uuid, number>;
  xp?: number;
}

// Engine-fired events on stage transitions / quest completion.
export type QuestEvent =
  | { kind: "spawn-npc"; npcId: string; tx: number; ty: number }
  | { kind: "give-item"; itemId: ItemId; quantity: number }
  | { kind: "unlock-quest"; questId: QuestId };

export type QuestStatus = "inactive" | "available" | "in-progress" | "completed" | "failed";

export interface PlayerQuestState {
  questId: QuestId;
  status: QuestStatus;
  currentStageIndex: number;
  choicesMade: string[];
  startedAtIso?: string;
  completedAtIso?: string;
}

// Legacy QuestState — retained because Quest.state still references it for
// pre-engine save records. New code should use QuestStatus.
export type QuestState =
  | "available"
  | "active"
  | "completed-good"
  | "completed-bad"
  | "completed-neutral"
  | "failed";

export interface QuestChoice {
  id: string;
  label: string;
  resultState: QuestState;
}

// ─── World, regions, settlements ────────────────────────────────────────────

export type SettlementDamageState = "intact" | "raided" | "razed" | "rebuilding";

export interface Region {
  id: Uuid;
  name: string;
  archetype:
    | "cosmopolitan-port"
    | "frontier-kingdom"
    | "elven-forest"
    | "dwarven-hold"
    | "remote-village";
  starterRaces: Race[];          // Race gating per PRD §7.3.
  v1Available: boolean;
}

export interface Settlement {
  id: Uuid;
  regionId: Uuid;
  principalityId: Uuid | null;   // v2.0 only.
  name: string;
  population: number;
  prosperity: number;            // [0, 100]
  damageState: SettlementDamageState;
  garrisonStrength: number;      // [0, 100]
}

export interface Threat {
  id: Uuid;
  regionId: Uuid;
  name: string;
  strength: number;
  objective: "raid" | "conquer" | "hold";
}

// ─── Economy ────────────────────────────────────────────────────────────────

export type SupplyTier = "glut" | "surplus" | "normal" | "shortage" | "scarcity";

export interface Good {
  id: Uuid;
  name: string;
  basePrice: number;             // In regional gold; modified by tier.
}

export interface RegionMarket {
  regionId: Uuid;
  goodId: Uuid;
  supplyTier: SupplyTier;
  demandTier: SupplyTier;
  lastPriceTick: IsoDateTime;
}

// ─── Reputation, factions, principalities ───────────────────────────────────

export interface Faction {
  id: Uuid;
  name: string;
  alignment: Alignment;
  rivalFactionIds: Uuid[];       // Mutually-exclusive arcs.
}

export interface Principality {
  id: Uuid;
  name: string;
  treasury: number;
  taxBase: number;
  garrisonStrength: number;
  neighborIds: Uuid[];
}

// ─── Simulation events (v2.0) ───────────────────────────────────────────────

export type SimulationEventKind =
  | "settlement.razed"
  | "settlement.rebuilt"
  | "principality.treasury.changed"
  | "principality.garrison.changed"
  | "threat.spawned"
  | "threat.defeated"
  | "deity.favor.changed"
  | "market.tier.changed";

export interface SimulationEvent {
  id: Uuid;
  kind: SimulationEventKind;
  actorId: Uuid;
  payload: Record<string, unknown>;
  occurredAt: IsoDateTime;
}

// ─── Save file (v1.0) ───────────────────────────────────────────────────────

export interface SaveFile {
  schemaVersion: number;
  player: Player;
  characters: Character[];
  companions: Companion[];
  party: Party;
  inventories: Inventory[];
  equipments: Equipment[];
  quests: Quest[];
  settlements: Settlement[];     // v1.0: only the player's region; v2.0: subscribed regions.
  factions: Faction[];
  principalities: Principality[]; // v2.0
  markets: RegionMarket[];
  notoriety: number;
  factionReputation: Record<Uuid, number>;
  deathEventLog: DeathEvent[];   // Anti-cheat: companion permadeath audit trail.
  lastSavedAt: IsoDateTime;
}

export interface DeathEvent {
  id: Uuid;
  characterId: Uuid;             // Hero or companion.
  occurredAt: IsoDateTime;
  cause: string;
  resolvedBy: "fallback-resurrect" | "deity-intercession" | "permadeath";
}
