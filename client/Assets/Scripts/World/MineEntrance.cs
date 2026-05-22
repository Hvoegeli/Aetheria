using UnityEngine;
using Aetheria.Quest;
using Aetheria.UI;

namespace Aetheria.World
{
    /// <summary>
    /// Mine-entrance interactable and gate. Won't open without the
    /// find-foreman quest accepted. On E press with the quest active it
    /// transitions into the real Mine interior scene (preserving the village
    /// position); the mine's own interactables fire the quest objectives.
    /// </summary>
    public class MineEntrance : MonoBehaviour
    {
        [SerializeField] private float _interactRange = 1.5f;
        [SerializeField] private string _gateQuestId = "quest.find-foreman";

        private Transform _player;
        private GUIStyle _hintStyle;

        private void Start()
        {
            PlayerController controller = FindObjectOfType<PlayerController>();
            if (controller != null) _player = controller.transform;
        }

        private void Update()
        {
            if (_player == null) return;
            if (DialoguePanel.Instance != null && DialoguePanel.Instance.IsOpen) return;

            float sqr = ((Vector2)(_player.position - transform.position)).sqrMagnitude;
            if (sqr > _interactRange * _interactRange) return;

            if (Input.GetKeyDown(KeyCode.E))
            {
                if (QuestEngine.IsAccepted(_gateQuestId))
                {
                    SceneTransition.EnterInterior("Mine", _player.position);
                }
                else
                {
                    DialoguePanel.Instance?.ShowToast("You should speak to Maela first.", seconds: 2.5f);
                }
            }
        }

        private void OnGUI()
        {
            if (_player == null) return;
            if (DialoguePanel.Instance != null && DialoguePanel.Instance.IsOpen) return;

            float sqr = ((Vector2)(_player.position - transform.position)).sqrMagnitude;
            if (sqr > _interactRange * _interactRange) return;

            if (_hintStyle == null)
            {
                _hintStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 14,
                    alignment = TextAnchor.MiddleCenter,
                    normal = { textColor = Color.white },
                };
            }

            string hint = QuestEngine.IsAccepted(_gateQuestId)
                ? "[E] Enter the mine"
                : "[E] (locked — talk to Maela first)";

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
