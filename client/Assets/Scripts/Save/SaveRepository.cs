using System;
using System.IO;
using UnityEngine;

namespace Aetheria.Save
{
    /// <summary>
    /// Single entry point for all persistent game-state mutations.
    /// JSON-file backend at <c>Application.persistentDataPath/save.json</c>.
    /// SQLite migration is deferred (see ADR-0006); the public API will not
    /// change when the backend swaps. Per CLAUDE.md, no feature code may
    /// bypass this class to write game state directly.
    /// </summary>
    public class SaveRepository
    {
        private const string SaveFileName = "save.json";

        private static SaveRepository _instance;
        public static SaveRepository Instance => _instance ??= new SaveRepository();

        private string SavePath => Path.Combine(Application.persistentDataPath, SaveFileName);
        private string TmpPath => SavePath + ".tmp";

        private GameState _cached;

        private SaveRepository() { }

        public GameState Load()
        {
            if (_cached != null) return _cached;

            if (!File.Exists(SavePath))
            {
                _cached = new GameState();
                return _cached;
            }

            try
            {
                string json = File.ReadAllText(SavePath);
                _cached = JsonUtility.FromJson<GameState>(json) ?? new GameState();
            }
            catch (Exception e)
            {
                Debug.LogError($"[SaveRepository] Failed to read {SavePath}: {e.Message}. Falling back to fresh state.");
                _cached = new GameState();
            }

            return _cached;
        }

        public void Save(GameState state)
        {
            if (state == null) throw new ArgumentNullException(nameof(state));

            // Permadeath protection: any stamps already on disk are merged in.
            // Callers cannot accidentally erase a death by saving a state that
            // omits previously-stamped companions.
            GameState prior = LoadFresh();
            if (prior != null)
            {
                foreach (CompanionDeathStamp prev in prior.DeathStamps)
                {
                    if (!state.DeathStamps.Exists(s => s.CompanionId == prev.CompanionId))
                    {
                        state.DeathStamps.Add(prev);
                    }
                }
            }

            state.LastSavedAtIso = DateTime.UtcNow.ToString("o");
            string json = JsonUtility.ToJson(state, prettyPrint: true);

            File.WriteAllText(TmpPath, json);
            if (File.Exists(SavePath)) File.Delete(SavePath);
            File.Move(TmpPath, SavePath);

            _cached = state;
        }

        public void StampDeath(string companionId)
        {
            if (string.IsNullOrEmpty(companionId)) throw new ArgumentException("companionId required");

            GameState state = Load();
            if (state.DeathStamps.Exists(s => s.CompanionId == companionId))
            {
                return; // already stamped — irreversible
            }

            state.DeathStamps.Add(new CompanionDeathStamp
            {
                CompanionId = companionId,
                DiedAtIso = DateTime.UtcNow.ToString("o"),
            });

            Save(state);
        }

        public bool IsDead(string companionId)
        {
            return Load().DeathStamps.Exists(s => s.CompanionId == companionId);
        }

        public bool IsQuestAccepted(string questId)
        {
            if (string.IsNullOrEmpty(questId)) return false;
            return Load().AcceptedQuests.Contains(questId);
        }

        public bool IsQuestCompleted(string questId)
        {
            if (string.IsNullOrEmpty(questId)) return false;
            return Load().CompletedQuests.Contains(questId);
        }

        public void AcceptQuest(string questId)
        {
            if (string.IsNullOrEmpty(questId)) return;
            GameState state = Load();
            if (state.AcceptedQuests.Contains(questId)) return;
            state.AcceptedQuests.Add(questId);
            Save(state);
        }

        public void CompleteQuest(string questId)
        {
            if (string.IsNullOrEmpty(questId)) return;
            GameState state = Load();
            if (!state.AcceptedQuests.Contains(questId)) return;
            if (state.CompletedQuests.Contains(questId)) return;
            state.CompletedQuests.Add(questId);
            Save(state);
        }

        public int GetGold() => Load().Gold;

        public bool SpendGold(int amount)
        {
            if (amount <= 0) return true;
            GameState state = Load();
            if (state.Gold < amount) return false;
            state.Gold -= amount;
            Save(state);
            return true;
        }

        public void EarnGold(int amount)
        {
            if (amount <= 0) return;
            GameState state = Load();
            state.Gold += amount;
            Save(state);
        }

        public void AddItem(string itemId, int qty = 1)
        {
            if (string.IsNullOrEmpty(itemId) || qty <= 0) return;
            GameState state = Load();
            InventoryEntry existing = state.Inventory.Find(e => e.ItemId == itemId);
            if (existing != null)
            {
                existing.Quantity += qty;
            }
            else
            {
                state.Inventory.Add(new InventoryEntry { ItemId = itemId, Quantity = qty });
            }
            Save(state);
        }

        public bool RemoveItem(string itemId, int qty = 1)
        {
            if (string.IsNullOrEmpty(itemId) || qty <= 0) return false;
            GameState state = Load();
            InventoryEntry existing = state.Inventory.Find(e => e.ItemId == itemId);
            if (existing == null || existing.Quantity < qty) return false;
            existing.Quantity -= qty;
            if (existing.Quantity <= 0) state.Inventory.Remove(existing);
            Save(state);
            return true;
        }

        private GameState LoadFresh()
        {
            if (!File.Exists(SavePath)) return null;
            try
            {
                string json = File.ReadAllText(SavePath);
                return JsonUtility.FromJson<GameState>(json);
            }
            catch
            {
                return null;
            }
        }
    }
}
