#!/usr/bin/env node
// Seed-data validator for Aetheria Reborn.
// Runs schema-shape and cross-reference checks against seed/*.json.
// Enums are mirrored from schemas/types.ts — keep them in sync.
//
// Exit 0 = all errors resolved (warnings allowed).
// Exit 1 = at least one hard error.

import { readFileSync } from "node:fs";
import { fileURLToPath } from "node:url";
import { dirname, resolve } from "node:path";

const HERE = dirname(fileURLToPath(import.meta.url));
const REPO = resolve(HERE, "..", "..");

const ALIGNMENTS = new Set([
  "lawful-good", "neutral-good", "chaotic-good",
  "lawful-neutral", "true-neutral", "chaotic-neutral",
  "lawful-evil", "neutral-evil", "chaotic-evil",
]);
const RACES = new Set([
  "human", "halfling", "dwarf", "elf", "half-elf",
  "tiefling", "half-orc", "gnome",
]);
const CLASS_IDS = new Set(["fighter", "spell-caster", "ranger", "bard"]);
const DEITY_DOMAINS = new Set([
  "trade", "hunt", "forge", "justice", "knowledge",
  "war", "death", "nature", "trickery",
]);
const EQUIPMENT_SLOTS = new Set([
  "head", "chest", "hands", "legs", "feet",
  "weapon", "off-hand", "ring1", "ring2", "amulet", "cloak",
]);
const ITEM_CATEGORIES = new Set([
  "weapon", "armor", "consumable", "quest", "bag", "currency",
]);
const ACTION_COSTS = new Set(["move", "action", "bonus", "reaction"]);
const EFFECT_KINDS = new Set([
  "damage", "heal", "buff", "debuff", "movement", "status",
]);
const RARITIES = new Set(["common", "uncommon", "rare", "epic", "legendary"]);

const errors = [];
const warnings = [];

const err = (msg) => errors.push(msg);
const warn = (msg) => warnings.push(msg);

const loadJson = (relative) => {
  const path = resolve(REPO, relative);
  return JSON.parse(readFileSync(path, "utf8"));
};

const isUuid = (s) =>
  typeof s === "string" &&
  /^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/i.test(s);

// ─── deities ────────────────────────────────────────────────────────────────

const deities = loadJson("seed/deities.json").deities;
const deityIds = new Set();
for (const d of deities) {
  const where = `deities[${d.name ?? d.id}]`;
  if (!isUuid(d.id)) err(`${where}: id is not a uuid`);
  if (deityIds.has(d.id)) err(`${where}: duplicate id ${d.id}`);
  deityIds.add(d.id);
  if (typeof d.name !== "string" || !d.name) err(`${where}: missing name`);
  if (!DEITY_DOMAINS.has(d.domain)) err(`${where}: invalid domain "${d.domain}"`);
  if (!ALIGNMENTS.has(d.alignment)) err(`${where}: invalid alignment "${d.alignment}"`);
  if (!Array.isArray(d.rivalDeityIds)) err(`${where}: rivalDeityIds must be an array`);
  if (typeof d.passiveBoonId !== "string") err(`${where}: missing passiveBoonId`);
  if (typeof d.signatureBoonId !== "string") err(`${where}: missing signatureBoonId`);
}

for (const d of deities) {
  for (const r of d.rivalDeityIds ?? []) {
    if (!deityIds.has(r)) err(`deities[${d.name}]: rivalDeityId ${r} does not resolve`);
  }
}

const reciprocated = new Set();
for (const d of deities) {
  for (const r of d.rivalDeityIds ?? []) {
    const rival = deities.find((x) => x.id === r);
    if (rival && !rival.rivalDeityIds.includes(d.id)) {
      const key = [d.id, r].sort().join("|");
      if (!reciprocated.has(key)) {
        warn(`deities: rivalry ${d.name} -> ${rival.name} is not reciprocated`);
        reciprocated.add(key);
      }
    }
  }
}

// ─── abilities ──────────────────────────────────────────────────────────────

const abilities = loadJson("seed/abilities.json").abilities;
const abilityIds = new Set();
for (const a of abilities) {
  const where = `abilities[${a.id}]`;
  if (typeof a.id !== "string" || !a.id) err(`${where}: missing id`);
  if (abilityIds.has(a.id)) err(`${where}: duplicate id`);
  abilityIds.add(a.id);
  if (a.classId !== "any" && !CLASS_IDS.has(a.classId))
    err(`${where}: invalid classId "${a.classId}"`);
  if (!ACTION_COSTS.has(a.actionCost))
    err(`${where}: invalid actionCost "${a.actionCost}"`);
  if (typeof a.range !== "number" || a.range < 0)
    err(`${where}: range must be a non-negative number`);
  if (!a.effect || !EFFECT_KINDS.has(a.effect.kind))
    err(`${where}: invalid effect.kind "${a.effect?.kind}"`);
}

for (const d of deities) {
  if (!abilityIds.has(d.passiveBoonId))
    err(`deities[${d.name}]: passiveBoonId "${d.passiveBoonId}" not in abilities catalog`);
  if (!abilityIds.has(d.signatureBoonId))
    err(`deities[${d.name}]: signatureBoonId "${d.signatureBoonId}" not in abilities catalog`);
}

// ─── items ──────────────────────────────────────────────────────────────────

const items = loadJson("seed/items.json").items;
const itemIds = new Set();
for (const it of items) {
  const where = `items[${it.name ?? it.id}]`;
  if (!isUuid(it.id)) err(`${where}: id is not a uuid`);
  if (itemIds.has(it.id)) err(`${where}: duplicate id`);
  itemIds.add(it.id);
  if (!ITEM_CATEGORIES.has(it.category))
    err(`${where}: invalid category "${it.category}"`);
  if (it.slot !== null && !EQUIPMENT_SLOTS.has(it.slot))
    err(`${where}: invalid slot "${it.slot}"`);
  if (typeof it.weight !== "number" || it.weight < 0)
    err(`${where}: weight must be non-negative number`);
  if (typeof it.capacityBonus !== "number" || it.capacityBonus < 0)
    err(`${where}: capacityBonus must be non-negative integer`);
  if (!RARITIES.has(it.rarity)) err(`${where}: invalid rarity "${it.rarity}"`);
  if ((it.category === "quest" || it.category === "currency") && it.weight !== 0)
    warn(`${where}: ${it.category} items should have weight 0 (got ${it.weight})`);
}

const usedCategories = new Set(items.map((i) => i.category));
for (const cat of ITEM_CATEGORIES) {
  if (!usedCategories.has(cat))
    warn(`items: ItemCategory "${cat}" is declared in types.ts but no seed item uses it`);
}

// ─── companions ─────────────────────────────────────────────────────────────

const companions = loadJson("seed/companions.json").companions;
const companionIds = new Set();
const companionCharacterIds = new Set();
for (const c of companions) {
  const where = `companions[${c._meta?.displayName ?? c.id}]`;
  if (!isUuid(c.id)) err(`${where}: id is not a uuid`);
  if (companionIds.has(c.id)) err(`${where}: duplicate id`);
  companionIds.add(c.id);
  if (!isUuid(c.characterId)) err(`${where}: characterId is not a uuid`);
  if (companionCharacterIds.has(c.characterId))
    err(`${where}: duplicate characterId`);
  companionCharacterIds.add(c.characterId);
  if (c.deityId !== null && !deityIds.has(c.deityId))
    err(`${where}: deityId "${c.deityId}" does not resolve`);
  if (typeof c.loyalty !== "number" || c.loyalty < 0 || c.loyalty > 100)
    err(`${where}: loyalty must be in [0, 100]`);
  if (typeof c.alive !== "boolean") err(`${where}: alive must be boolean`);
  if (c._meta?.race && !RACES.has(c._meta.race))
    err(`${where}: _meta.race "${c._meta.race}" not in Race enum`);
  if (c._meta?.classId && !CLASS_IDS.has(c._meta.classId))
    err(`${where}: _meta.classId "${c._meta.classId}" not in ClassId enum`);
}

// ─── report ─────────────────────────────────────────────────────────────────

const colour = process.stdout.isTTY;
const red = (s) => (colour ? `\x1b[31m${s}\x1b[0m` : s);
const yellow = (s) => (colour ? `\x1b[33m${s}\x1b[0m` : s);
const green = (s) => (colour ? `\x1b[32m${s}\x1b[0m` : s);

console.log(`Seed validation: ${deities.length} deities, ${abilities.length} abilities, ${items.length} items, ${companions.length} companions.`);

if (warnings.length) {
  console.log(`\n${yellow(`${warnings.length} warning${warnings.length === 1 ? "" : "s"}:`)}`);
  for (const w of warnings) console.log(`  ${yellow("warn")}  ${w}`);
}

if (errors.length) {
  console.log(`\n${red(`${errors.length} error${errors.length === 1 ? "" : "s"}:`)}`);
  for (const e of errors) console.log(`  ${red("err ")}  ${e}`);
  console.log(`\n${red("FAIL")}`);
  process.exit(1);
}

console.log(`\n${green("PASS")}`);
