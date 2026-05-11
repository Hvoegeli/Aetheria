using UnityEngine;
using Aetheria.UI;
using Aetheria.Save;
using Aetheria.Quest;

namespace Aetheria.World
{
    /// <summary>
    /// Polls all NPCs in the scene each frame, finds the nearest one within
    /// range, and shows an "[E] Talk to ..." prompt. On E key the dialogue
    /// panel opens with that NPC's lines and the talk is recorded in the
    /// game state so the smoke test can verify save/load.
    /// </summary>
    public class PlayerInteraction : MonoBehaviour
    {
        [SerializeField] private float _talkRange = 1.2f;

        private NPC[] _npcs;
        private NPC _nearest;
        private GUIStyle _hintStyle;

        private void Start()
        {
            _npcs = FindObjectsOfType<NPC>();
        }

        private void Update()
        {
            if ((DialoguePanel.Instance != null && DialoguePanel.Instance.IsOpen) ||
                (TradingPanel.Instance != null && TradingPanel.Instance.IsOpen))
            {
                _nearest = null;
                return;
            }

            _nearest = null;
            float nearestSqr = _talkRange * _talkRange;
            foreach (NPC npc in _npcs)
            {
                if (npc == null) continue;
                float sqr = ((Vector2)(npc.transform.position - transform.position)).sqrMagnitude;
                if (sqr <= nearestSqr)
                {
                    nearestSqr = sqr;
                    _nearest = npc;
                }
            }

            if (_nearest != null && Input.GetKeyDown(KeyCode.E))
            {
                StartTalking(_nearest);
            }
        }

        private void StartTalking(NPC npc)
        {
            // Merchants open the trading panel instead of showing dialogue.
            if (npc is MerchantNPC merchant)
            {
                TradingPanel.Instance?.OpenWith(merchant);
                MarkTalked(npc.Id);
                return;
            }

            var src = npc.CurrentLines;
            string[] lines = new string[src.Count];
            for (int i = 0; i < src.Count; i++) lines[i] = src[i];

            // Engine-driven quest offer — pull whatever quest this NPC has
            // offerable RIGHT NOW (engine respects prereqs + locks + status).
            QuestDefinition offer = npc.NextOfferableQuest();
            string questId = offer?.id;
            string questTitle = offer?.title;

            DialoguePanel.Instance?.Show(npc.DisplayName, lines, questId, questTitle);
            MarkTalked(npc.Id);

            // Quest-engine notification: any "talk to <npcId>" objective on
            // an active quest advances on initiation. The player has
            // committed to talking; reading the lines is optional.
            QuestEngine.Notify("talk", npc.Id);
        }

        private void MarkTalked(string npcId)
        {
            GameState state = SaveRepository.Instance.Load();
            if (!state.NPCsTalkedTo.Contains(npcId))
            {
                state.NPCsTalkedTo.Add(npcId);
                SaveRepository.Instance.Save(state);
            }
        }

        private void OnGUI()
        {
            if (_nearest == null) return;
            if (DialoguePanel.Instance != null && DialoguePanel.Instance.IsOpen) return;

            if (_hintStyle == null)
            {
                _hintStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 14,
                    alignment = TextAnchor.MiddleCenter,
                    normal = { textColor = Color.white },
                };
            }

            string hint = $"[E] Talk to {_nearest.DisplayName}";
            float w = 320f;
            float h = 32f;
            float x = (Screen.width - w) / 2f;
            float y = Screen.height * 0.18f;

            GUI.color = new Color(0f, 0f, 0f, 0.55f);
            GUI.DrawTexture(new Rect(x, y, w, h), Texture2D.whiteTexture);
            GUI.color = Color.white;
            GUI.Label(new Rect(x, y + 6, w, h - 6), hint, _hintStyle);
        }
    }
}
