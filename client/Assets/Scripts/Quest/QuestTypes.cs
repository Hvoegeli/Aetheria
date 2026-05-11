using System;
using System.Collections.Generic;

namespace Aetheria.Quest
{
    // Quest catalog (definition) — authored in Resources/Data/quests.json.
    // Mirrors schemas/types.ts → Quest. Per PRD §11, single typed engine, JSON-defined.

    [Serializable]
    public class QuestDefinition
    {
        public string id;
        public string kind;            // main | side | bounty | world | achievement
        public string title;
        public string description;
        public string giverId;         // npc id, optional
        public List<QuestStage> stages = new();
        public QuestReward rewards;
        public List<QuestEvent> onComplete = new();
        public List<string> prerequisiteQuestIds = new();   // must be Completed first
        public List<string> lockedByQuestIds = new();        // any of these Active/Completed → this quest is locked out
    }

    [Serializable]
    public class QuestStage
    {
        public string id;
        public string description;
        public QuestObjective objective;
    }

    [Serializable]
    public class QuestObjective
    {
        public string kind;            // talk | enter-zone | pickup | kill | deliver
        public string description;
        public string npcId;
        public string zoneId;
        public string itemId;
        public int count;
    }

    [Serializable]
    public class QuestReward
    {
        public int gold;
        public List<RewardItem> items = new();
        public int xp;
        // favor / reputation deltas wait on TASK-0104 / TASK-0204
    }

    [Serializable]
    public class RewardItem
    {
        public string itemId;
        public int quantity;
    }

    [Serializable]
    public class QuestEvent
    {
        public string kind;            // spawn-npc | give-item | unlock-quest
        public string npcId;
        public int tx;
        public int ty;
        public string itemId;
        public int quantity;
        public string questId;
    }

    // Wire JSON wrapper — JsonUtility needs a typed root.
    [Serializable]
    public class QuestCatalogFile
    {
        public List<QuestDefinition> quests = new();
    }

    // Player runtime state, persisted in GameState.QuestStates.

    public enum QuestStatus
    {
        Inactive,
        Available,
        InProgress,
        Completed,
        Failed,
    }

    [Serializable]
    public class PlayerQuestState
    {
        public string questId;
        public QuestStatus status = QuestStatus.Inactive;
        public int currentStageIndex;
        public List<string> choicesMade = new();
        public string startedAtIso = "";
        public string completedAtIso = "";
    }
}
