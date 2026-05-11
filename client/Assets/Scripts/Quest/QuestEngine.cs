using System;
using System.Collections.Generic;
using UnityEngine;
using Aetheria.Save;

namespace Aetheria.Quest
{
    /// <summary>
    /// Single typed engine for all quest categories per PRD §11. Loads
    /// QuestDefinition catalog from Resources/Data/quests.json on first
    /// access. Holds the player's PlayerQuestState list (persisted via
    /// SaveRepository.GameState.QuestStates). Sources of game events call
    /// Notify(); the engine matches against the active stage's objective and
    /// advances. UI surfaces query read-only.
    /// </summary>
    public static class QuestEngine
    {
        private static Dictionary<string, QuestDefinition> _catalog;
        private static bool _loaded;

        // Events fired so UI / scene can react. Toast + journal subscribe.
        public static event Action<QuestDefinition> OnQuestAccepted;
        public static event Action<QuestDefinition, QuestStage> OnStageAdvanced;
        public static event Action<QuestDefinition> OnQuestCompleted;

        // ---- catalog ----

        public static void EnsureLoaded()
        {
            if (_loaded) return;
            _catalog = new Dictionary<string, QuestDefinition>();
            TextAsset asset = Resources.Load<TextAsset>("Data/quests");
            if (asset == null)
            {
                Debug.LogError("[QuestEngine] Resources/Data/quests.json not found.");
                _loaded = true;
                return;
            }
            QuestCatalogFile parsed;
            try { parsed = JsonUtility.FromJson<QuestCatalogFile>(asset.text); }
            catch (Exception e) { Debug.LogError($"[QuestEngine] Failed to parse quests.json: {e.Message}"); _loaded = true; return; }
            foreach (QuestDefinition q in parsed.quests)
            {
                if (string.IsNullOrEmpty(q.id)) continue;
                _catalog[q.id] = q;
            }
            _loaded = true;
        }

        public static QuestDefinition Get(string questId)
        {
            EnsureLoaded();
            return _catalog.TryGetValue(questId, out QuestDefinition q) ? q : null;
        }

        // ---- player state lookup ----

        public static PlayerQuestState GetState(string questId)
        {
            GameState gs = SaveRepository.Instance.Load();
            foreach (PlayerQuestState s in gs.QuestStates)
                if (s.questId == questId) return s;
            return null;
        }

        public static QuestStatus GetStatus(string questId)
        {
            PlayerQuestState s = GetState(questId);
            return s == null ? QuestStatus.Inactive : s.status;
        }

        public static bool IsAccepted(string questId) => GetStatus(questId) == QuestStatus.InProgress;
        public static bool IsCompleted(string questId) => GetStatus(questId) == QuestStatus.Completed;

        // ---- offering ----

        /// <summary>
        /// Returns the quests this NPC can offer right now: giverId match,
        /// status currently Inactive, prerequisites satisfied, no locks tripped.
        /// </summary>
        public static List<QuestDefinition> GetOfferableForNpc(string npcId)
        {
            EnsureLoaded();
            List<QuestDefinition> result = new();
            foreach (QuestDefinition q in _catalog.Values)
            {
                if (q.giverId != npcId) continue;
                if (GetStatus(q.id) != QuestStatus.Inactive) continue;
                if (!PrerequisitesSatisfied(q)) continue;
                if (IsLocked(q)) continue;
                result.Add(q);
            }
            return result;
        }

        private static bool PrerequisitesSatisfied(QuestDefinition q)
        {
            if (q.prerequisiteQuestIds == null) return true;
            foreach (string pre in q.prerequisiteQuestIds)
                if (GetStatus(pre) != QuestStatus.Completed) return false;
            return true;
        }

        private static bool IsLocked(QuestDefinition q)
        {
            if (q.lockedByQuestIds == null) return false;
            foreach (string lockId in q.lockedByQuestIds)
            {
                QuestStatus s = GetStatus(lockId);
                if (s == QuestStatus.InProgress || s == QuestStatus.Completed) return true;
            }
            return false;
        }

        // ---- accept / advance / complete ----

        public static void Accept(string questId)
        {
            QuestDefinition q = Get(questId);
            if (q == null) { Debug.LogWarning($"[QuestEngine] Accept failed — unknown quest '{questId}'"); return; }
            if (GetStatus(questId) != QuestStatus.Inactive) return;

            GameState gs = SaveRepository.Instance.Load();
            PlayerQuestState s = new()
            {
                questId = questId,
                status = QuestStatus.InProgress,
                currentStageIndex = 0,
                startedAtIso = DateTime.UtcNow.ToString("o"),
            };
            gs.QuestStates.Add(s);
            SaveRepository.Instance.Save(gs);

            Debug.Log($"[QuestEngine] Accepted '{questId}'");
            OnQuestAccepted?.Invoke(q);
        }

        /// <summary>
        /// Notify the engine that something happened. Walk active quests and
        /// advance any whose current stage objective matches.
        /// </summary>
        public static void Notify(string objectiveKind, string targetId)
        {
            EnsureLoaded();
            GameState gs = SaveRepository.Instance.Load();
            bool dirty = false;
            foreach (PlayerQuestState s in gs.QuestStates)
            {
                if (s.status != QuestStatus.InProgress) continue;
                QuestDefinition q = Get(s.questId);
                if (q == null) continue;
                if (s.currentStageIndex >= q.stages.Count) continue;
                QuestStage stage = q.stages[s.currentStageIndex];
                if (stage.objective == null) continue;
                if (stage.objective.kind != objectiveKind) continue;
                if (!ObjectiveTargetMatches(stage.objective, targetId)) continue;

                AdvanceLocked(q, s);
                dirty = true;
            }
            if (dirty) SaveRepository.Instance.Save(gs);
        }

        private static bool ObjectiveTargetMatches(QuestObjective o, string targetId)
        {
            switch (o.kind)
            {
                case "talk":       return o.npcId  == targetId;
                case "enter-zone": return o.zoneId == targetId;
                case "pickup":     return o.itemId == targetId;
                case "kill":       return o.npcId  == targetId; // npcId reused for enemy id
                case "deliver":    return o.npcId  == targetId;
                default: return false;
            }
        }

        private static void AdvanceLocked(QuestDefinition q, PlayerQuestState s)
        {
            s.currentStageIndex += 1;
            Debug.Log($"[QuestEngine] '{q.id}' advanced to stage {s.currentStageIndex}/{q.stages.Count}");

            if (s.currentStageIndex >= q.stages.Count)
            {
                CompleteLocked(q, s);
                return;
            }

            OnStageAdvanced?.Invoke(q, q.stages[s.currentStageIndex]);
        }

        private static void CompleteLocked(QuestDefinition q, PlayerQuestState s)
        {
            s.status = QuestStatus.Completed;
            s.completedAtIso = DateTime.UtcNow.ToString("o");
            Debug.Log($"[QuestEngine] '{q.id}' completed");
            DeliverRewards(q);
            FireEvents(q);
            OnQuestCompleted?.Invoke(q);
        }

        private static void DeliverRewards(QuestDefinition q)
        {
            if (q.rewards == null) return;
            if (q.rewards.gold > 0) SaveRepository.Instance.EarnGold(q.rewards.gold);
            if (q.rewards.items != null)
                foreach (RewardItem it in q.rewards.items)
                    SaveRepository.Instance.AddItem(it.itemId, it.quantity);
            // xp / favor / rep: wait on TASK-0017 + TASK-0104 + TASK-0204.
        }

        private static void FireEvents(QuestDefinition q)
        {
            if (q.onComplete == null) return;
            foreach (QuestEvent ev in q.onComplete)
            {
                switch (ev.kind)
                {
                    case "give-item": SaveRepository.Instance.AddItem(ev.itemId, ev.quantity); break;
                    // spawn-npc / unlock-quest: scene-level handlers subscribe to OnQuestCompleted.
                }
            }
        }

        // ---- read-only UI helpers ----

        public static List<QuestDefinition> GetActive()
        {
            EnsureLoaded();
            List<QuestDefinition> result = new();
            GameState gs = SaveRepository.Instance.Load();
            foreach (PlayerQuestState s in gs.QuestStates)
            {
                if (s.status != QuestStatus.InProgress) continue;
                QuestDefinition q = Get(s.questId);
                if (q != null) result.Add(q);
            }
            return result;
        }

        public static QuestStage CurrentStageOf(string questId)
        {
            QuestDefinition q = Get(questId);
            PlayerQuestState s = GetState(questId);
            if (q == null || s == null) return null;
            if (s.currentStageIndex >= q.stages.Count) return null;
            return q.stages[s.currentStageIndex];
        }
    }
}
