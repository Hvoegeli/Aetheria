using System.Collections.Generic;
using UnityEngine;
using Aetheria.Quest;

namespace Aetheria.World
{
    /// <summary>
    /// Placeholder NPC. Has a default set of dialogue lines, an optional quest
    /// offer (presented at the end of dialogue), and optional alt-lines that
    /// replace the default lines once a referenced quest is accepted. Real NPCs
    /// will pull from a richer schema (quest state, deity favor, faction
    /// reputation). This is enough for the smoke-test quest beat (Maela →
    /// Vela → mine).
    /// </summary>
    public class NPC : MonoBehaviour
    {
        [SerializeField] private string _id;
        [SerializeField] private string _displayName;
        [SerializeField] private List<string> _lines = new();
        [SerializeField] private List<string> _altLines = new();
        [SerializeField] private string _altLinesAfterQuest;
        [SerializeField] private string _offersQuestId;
        [SerializeField] private string _offersQuestTitle;

        public string Id => _id;
        public string DisplayName => _displayName;
        public string OffersQuestId => _offersQuestId;
        public string OffersQuestTitle => _offersQuestTitle;

        public IReadOnlyList<string> CurrentLines
        {
            get
            {
                if (!string.IsNullOrEmpty(_altLinesAfterQuest)
                    && _altLines.Count > 0
                    && QuestEngine.IsAccepted(_altLinesAfterQuest))
                {
                    return _altLines;
                }
                return _lines;
            }
        }

        /// <summary>
        /// Engine-driven quest offer: the NPC asks QuestEngine which quests
        /// have this NPC as giver, are Inactive, prerequisites satisfied, and
        /// not locked. Returns the first one (or null). Replaces the static
        /// _offersQuestId field — an NPC can now offer different quests over
        /// time as the player progresses (Vela offers find-foreman, then
        /// travel-to-dalrheim after find-foreman completes).
        /// </summary>
        public QuestDefinition NextOfferableQuest()
        {
            if (string.IsNullOrEmpty(_id)) return null;
            List<QuestDefinition> list = QuestEngine.GetOfferableForNpc(_id);
            return list.Count > 0 ? list[0] : null;
        }

        public bool ShouldOfferQuest => NextOfferableQuest() != null;

        public void Configure(string id, string displayName, IEnumerable<string> lines)
        {
            _id = id;
            _displayName = displayName;
            _lines.Clear();
            _lines.AddRange(lines);
        }

        public void ConfigureWithQuest(string id, string displayName, IEnumerable<string> lines,
            string offersQuestId, string offersQuestTitle,
            IEnumerable<string> altLines, string altLinesAfterQuest)
        {
            Configure(id, displayName, lines);
            _offersQuestId = offersQuestId ?? "";
            _offersQuestTitle = offersQuestTitle ?? "";
            _altLinesAfterQuest = altLinesAfterQuest ?? "";
            _altLines.Clear();
            if (altLines != null) _altLines.AddRange(altLines);
        }
    }
}
