using System;
using System.Collections.Generic;
using UnityEngine;
using Aetheria.Quest;

namespace Aetheria.Save
{
    /// <summary>
    /// Smoke-test player save shape. Real game state lives behind a richer
    /// schema (see schemas/types.ts). For now: just enough to prove the
    /// round-trip works (save → quit → load → equal).
    /// </summary>
    [Serializable]
    public class GameState
    {
        public string PlayerId = "anon";
        public Vector2 PlayerPosition = new Vector2(0f, -3f);
        public Vector2 LastVillagePosition = new Vector2(0f, -3f);
        public string CurrentSceneName = "SmokeTest";
        public List<string> NPCsTalkedTo = new();
        // Legacy flat lists — kept so existing save files still load. New
        // code reads QuestStates via QuestEngine; these get populated as a
        // mirror so older callers (DialoguePanel toast, MineEntrance gate)
        // still work during the transition.
        public List<string> AcceptedQuests = new();
        public List<string> CompletedQuests = new();
        public List<PlayerQuestState> QuestStates = new();
        public int Gold = 50;
        public List<InventoryEntry> Inventory = new() { new InventoryEntry { ItemId = "food-bread", Quantity = 1 } };
        public List<CompanionDeathStamp> DeathStamps = new();
        public string LastSavedAtIso = "";
    }

    [Serializable]
    public class InventoryEntry
    {
        public string ItemId;
        public int Quantity;
    }

    [Serializable]
    public class CompanionDeathStamp
    {
        public string CompanionId;
        public string DiedAtIso;
    }
}
