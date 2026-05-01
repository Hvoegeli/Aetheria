-- schema.sql — Aetheria Reborn Postgres DDL (v2.0 reference)
--
-- This is the canonical Postgres schema for the v2.0 backend. v1.0 is local
-- SQLite only; this file is the target for when P6 begins. It mirrors the
-- TypeScript shapes in `schemas/types.ts`.
--
-- Conventions:
--   * snake_case for tables and columns. Plural table names.
--   * UUIDs for all primary keys (use uuid-ossp or pgcrypto in app code).
--   * Per-service schemas; foreign keys WITHIN a service only.
--   * Every entity carries created_at / updated_at TIMESTAMPTZ NOT NULL.
--   * Soft delete via `deleted_at` only where business rules require recovery;
--     companion permadeath is hard.

-- ─── ENUMS ──────────────────────────────────────────────────────────────────

CREATE TYPE alignment AS ENUM (
  'lawful-good', 'neutral-good', 'chaotic-good',
  'lawful-neutral', 'true-neutral', 'chaotic-neutral',
  'lawful-evil', 'neutral-evil', 'chaotic-evil'
);

CREATE TYPE race AS ENUM (
  'human', 'halfling', 'dwarf', 'elf', 'half-elf', 'tiefling',
  'half-orc', 'gnome'
);

CREATE TYPE class_id AS ENUM (
  'fighter', 'spell-caster', 'ranger', 'bard'
);

CREATE TYPE difficulty AS ENUM ('villager', 'adventurer', 'hero');

CREATE TYPE deity_domain AS ENUM (
  'trade', 'hunt', 'forge', 'justice', 'knowledge',
  'war', 'death', 'nature', 'trickery'
);

CREATE TYPE supply_tier AS ENUM (
  'glut', 'surplus', 'normal', 'shortage', 'scarcity'
);

CREATE TYPE settlement_damage AS ENUM (
  'intact', 'raided', 'razed', 'rebuilding'
);

CREATE TYPE quest_kind   AS ENUM ('main', 'side', 'bounty', 'world', 'achievement');
CREATE TYPE quest_state  AS ENUM (
  'available', 'active', 'completed-good', 'completed-bad',
  'completed-neutral', 'failed'
);

CREATE TYPE combatant_origin AS ENUM ('hero', 'companion', 'hired', 'summoned');

-- ─── PLAYER SERVICE SCHEMA ──────────────────────────────────────────────────

CREATE SCHEMA player_svc;
SET search_path TO player_svc, public;

CREATE TABLE players (
  id UUID PRIMARY KEY,
  account_id TEXT NOT NULL UNIQUE,
  starting_region_id UUID NOT NULL,
  alignment alignment NOT NULL,
  deity_id UUID NULL,
  notoriety INTEGER NOT NULL DEFAULT 0
    CHECK (notoriety BETWEEN 0 AND 100),
  gold BIGINT NOT NULL DEFAULT 0,
  gems INTEGER NOT NULL DEFAULT 0,
  difficulty difficulty NOT NULL DEFAULT 'adventurer',
  created_at TIMESTAMPTZ NOT NULL DEFAULT now(),
  updated_at TIMESTAMPTZ NOT NULL DEFAULT now()
);
CREATE INDEX players_account_id_idx ON players (account_id);

CREATE TABLE faction_tokens (
  player_id  UUID NOT NULL REFERENCES players(id) ON DELETE CASCADE,
  faction_id UUID NOT NULL,
  amount INTEGER NOT NULL CHECK (amount >= 0),
  PRIMARY KEY (player_id, faction_id)
);

CREATE TABLE characters (
  id UUID PRIMARY KEY,
  player_id UUID NOT NULL REFERENCES players(id) ON DELETE CASCADE,
  race race NOT NULL,
  class_id class_id NOT NULL,
  level INTEGER NOT NULL CHECK (level BETWEEN 1 AND 20),
  xp BIGINT NOT NULL DEFAULT 0,
  str INTEGER NOT NULL, dex INTEGER NOT NULL, con INTEGER NOT NULL,
  intl INTEGER NOT NULL, wis INTEGER NOT NULL, cha INTEGER NOT NULL,
  inventory_id UUID NOT NULL,
  equipment_id UUID NOT NULL,
  created_at TIMESTAMPTZ NOT NULL DEFAULT now()
);
CREATE INDEX characters_player_id_idx ON characters (player_id);

CREATE TABLE companions (
  id UUID PRIMARY KEY,
  character_id UUID NOT NULL REFERENCES characters(id),
  deity_id UUID NULL,
  loyalty INTEGER NOT NULL DEFAULT 50 CHECK (loyalty BETWEEN 0 AND 100),
  alive BOOLEAN NOT NULL DEFAULT TRUE,
  death_event_id UUID NULL,
  personal_arc_state TEXT NOT NULL DEFAULT 'not-started',
  created_at TIMESTAMPTZ NOT NULL DEFAULT now(),
  updated_at TIMESTAMPTZ NOT NULL DEFAULT now()
);

CREATE TABLE chosen_status (
  character_id UUID PRIMARY KEY REFERENCES characters(id) ON DELETE CASCADE,
  deity_id UUID NOT NULL,
  resurrection_charges INTEGER NOT NULL DEFAULT 0
    CHECK (resurrection_charges >= 0),
  signature_boon_id TEXT NOT NULL
);

CREATE TABLE party_slots (
  player_id UUID NOT NULL REFERENCES players(id) ON DELETE CASCADE,
  slot SMALLINT NOT NULL CHECK (slot BETWEEN 0 AND 3),
  character_id UUID NOT NULL REFERENCES characters(id),
  origin combatant_origin NOT NULL,
  PRIMARY KEY (player_id, slot)
);

CREATE TABLE death_events (
  id UUID PRIMARY KEY,
  character_id UUID NOT NULL REFERENCES characters(id),
  occurred_at TIMESTAMPTZ NOT NULL DEFAULT now(),
  cause TEXT NOT NULL,
  resolved_by TEXT NOT NULL
    CHECK (resolved_by IN ('fallback-resurrect','deity-intercession','permadeath'))
);
CREATE INDEX death_events_character_id_idx ON death_events (character_id);

-- ─── INVENTORY (within player service) ──────────────────────────────────────

CREATE TABLE item_templates (
  id UUID PRIMARY KEY,
  name TEXT NOT NULL,
  category TEXT NOT NULL,
  weight NUMERIC(6,2) NOT NULL DEFAULT 0,
  slot TEXT NULL,
  capacity_bonus INTEGER NOT NULL DEFAULT 0,
  rarity TEXT NOT NULL
);

CREATE TABLE inventories (
  id UUID PRIMARY KEY,
  capacity NUMERIC(6,2) NOT NULL
);

CREATE TABLE inventory_items (
  inventory_id UUID NOT NULL REFERENCES inventories(id) ON DELETE CASCADE,
  item_id UUID NOT NULL,
  template_id UUID NOT NULL REFERENCES item_templates(id),
  bucket TEXT NOT NULL CHECK (bucket IN ('carried','quest')),
  PRIMARY KEY (inventory_id, item_id)
);

CREATE TABLE equipments (
  id UUID PRIMARY KEY
);

CREATE TABLE equipment_slots (
  equipment_id UUID NOT NULL REFERENCES equipments(id) ON DELETE CASCADE,
  slot TEXT NOT NULL,
  item_id UUID NOT NULL,
  PRIMARY KEY (equipment_id, slot)
);

-- ─── QUEST SERVICE SCHEMA ───────────────────────────────────────────────────

CREATE SCHEMA quest_svc;
SET search_path TO quest_svc, public;

CREATE TABLE quests (
  id TEXT PRIMARY KEY,           -- Stable text id from authored content.
  player_id UUID NOT NULL,       -- Cross-service ref; no FK by design.
  kind quest_kind NOT NULL,
  title TEXT NOT NULL,
  state quest_state NOT NULL DEFAULT 'available',
  updated_at TIMESTAMPTZ NOT NULL DEFAULT now()
);
CREATE INDEX quests_player_id_idx ON quests (player_id);
CREATE INDEX quests_state_idx ON quests (state);

CREATE TABLE quest_choices_made (
  quest_id TEXT NOT NULL REFERENCES quests(id) ON DELETE CASCADE,
  choice_id TEXT NOT NULL,
  chosen_at TIMESTAMPTZ NOT NULL DEFAULT now(),
  PRIMARY KEY (quest_id, choice_id)
);

-- ─── ECONOMY SERVICE SCHEMA ─────────────────────────────────────────────────

CREATE SCHEMA economy_svc;
SET search_path TO economy_svc, public;

CREATE TABLE goods (
  id UUID PRIMARY KEY,
  name TEXT NOT NULL,
  base_price NUMERIC(10,2) NOT NULL
);

CREATE TABLE region_markets (
  region_id UUID NOT NULL,
  good_id UUID NOT NULL REFERENCES goods(id),
  supply_tier supply_tier NOT NULL DEFAULT 'normal',
  demand_tier supply_tier NOT NULL DEFAULT 'normal',
  last_price_tick TIMESTAMPTZ NOT NULL DEFAULT now(),
  PRIMARY KEY (region_id, good_id)
);

-- ─── WORLD SERVICE SCHEMA ───────────────────────────────────────────────────

CREATE SCHEMA world_svc;
SET search_path TO world_svc, public;

CREATE TABLE regions (
  id UUID PRIMARY KEY,
  name TEXT NOT NULL,
  archetype TEXT NOT NULL,
  v1_available BOOLEAN NOT NULL DEFAULT FALSE
);

CREATE TABLE settlements (
  id UUID PRIMARY KEY,
  region_id UUID NOT NULL REFERENCES regions(id),
  principality_id UUID NULL,
  name TEXT NOT NULL,
  population INTEGER NOT NULL,
  prosperity INTEGER NOT NULL DEFAULT 50 CHECK (prosperity BETWEEN 0 AND 100),
  damage_state settlement_damage NOT NULL DEFAULT 'intact',
  garrison_strength INTEGER NOT NULL DEFAULT 50
    CHECK (garrison_strength BETWEEN 0 AND 100),
  updated_at TIMESTAMPTZ NOT NULL DEFAULT now()
);
CREATE INDEX settlements_region_id_idx ON settlements (region_id);

CREATE TABLE principalities (
  id UUID PRIMARY KEY,
  name TEXT NOT NULL,
  treasury BIGINT NOT NULL DEFAULT 0,
  tax_base BIGINT NOT NULL DEFAULT 0,
  garrison_strength INTEGER NOT NULL DEFAULT 50,
  updated_at TIMESTAMPTZ NOT NULL DEFAULT now()
);

CREATE TABLE principality_neighbors (
  principality_id UUID NOT NULL REFERENCES principalities(id) ON DELETE CASCADE,
  neighbor_id UUID NOT NULL REFERENCES principalities(id) ON DELETE CASCADE,
  PRIMARY KEY (principality_id, neighbor_id),
  CHECK (principality_id <> neighbor_id)
);

CREATE TABLE threats (
  id UUID PRIMARY KEY,
  region_id UUID NOT NULL REFERENCES regions(id),
  name TEXT NOT NULL,
  strength INTEGER NOT NULL,
  objective TEXT NOT NULL CHECK (objective IN ('raid','conquer','hold'))
);

-- ─── DEITY SERVICE SCHEMA ───────────────────────────────────────────────────

CREATE SCHEMA deity_svc;
SET search_path TO deity_svc, public;

CREATE TABLE deities (
  id UUID PRIMARY KEY,
  name TEXT NOT NULL,
  domain deity_domain NOT NULL,
  alignment alignment NOT NULL,
  passive_boon_id TEXT NOT NULL,
  signature_boon_id TEXT NOT NULL
);

CREATE TABLE deity_rivalries (
  deity_id UUID NOT NULL REFERENCES deities(id) ON DELETE CASCADE,
  rival_id UUID NOT NULL REFERENCES deities(id) ON DELETE CASCADE,
  PRIMARY KEY (deity_id, rival_id),
  CHECK (deity_id <> rival_id)
);

CREATE TABLE deity_favor (
  player_id UUID NOT NULL,       -- cross-service ref
  deity_id UUID NOT NULL REFERENCES deities(id),
  favor INTEGER NOT NULL DEFAULT 0
    CHECK (favor BETWEEN -100 AND 100),
  PRIMARY KEY (player_id, deity_id)
);

-- ─── SIMULATION SERVICE SCHEMA ──────────────────────────────────────────────

CREATE SCHEMA simulation_svc;
SET search_path TO simulation_svc, public;

CREATE TABLE simulation_events (
  id UUID PRIMARY KEY,
  kind TEXT NOT NULL,
  actor_id UUID NOT NULL,
  payload JSONB NOT NULL,
  occurred_at TIMESTAMPTZ NOT NULL DEFAULT now()
);
CREATE INDEX simulation_events_kind_idx       ON simulation_events (kind);
CREATE INDEX simulation_events_occurred_at_idx ON simulation_events (occurred_at);

-- ─── HOUSEKEEPING ───────────────────────────────────────────────────────────

-- Reset search_path
SET search_path TO public;
