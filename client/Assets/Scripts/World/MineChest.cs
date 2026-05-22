using UnityEngine;
using Aetheria.Save;
using Aetheria.Inventory;
using Aetheria.UI;

namespace Aetheria.World
{
    /// <summary>
    /// An optional lootable chest in a mine side-chamber. On first interact it
    /// deposits one random COMMON item into the player's inventory and reports
    /// it above the player's head, then stays open/empty.
    ///
    /// Class-biased loot is intentionally NOT implemented: GameState has no
    /// player class yet (character creation is TASK-0101). Until then we roll
    /// from the basic common gear. Revisit when classes exist.
    /// </summary>
    public class MineChest : MonoBehaviour
    {
        [SerializeField] private float _interactRange = 1.4f;

        private static readonly string[] CommonLoot =
        {
            "weapon-dagger",
            "weapon-shortsword",
            "weapon-quarterstaff",
            "armor-padded",
        };

        private Transform _player;
        private bool _opened;
        private GUIStyle _hintStyle;

        private void Start()
        {
            PlayerController controller = FindObjectOfType<PlayerController>();
            if (controller != null) _player = controller.transform;
        }

        private void Update()
        {
            if (_opened || _player == null) return;
            if (DialoguePanel.Instance != null && DialoguePanel.Instance.IsOpen) return;
            if (!InRange()) return;

            if (Input.GetKeyDown(KeyCode.E)) Open();
        }

        private bool InRange()
        {
            float sqr = ((Vector2)(_player.position - transform.position)).sqrMagnitude;
            return sqr <= _interactRange * _interactRange;
        }

        private void Open()
        {
            _opened = true;

            string itemId = CommonLoot[Random.Range(0, CommonLoot.Length)];
            SaveRepository.Instance.AddItem(itemId);

            Item item = ItemCatalog.Get(itemId);
            string name = item != null ? item.DisplayName : itemId;
            PlayerTextBubble.Show(_player, $"You found: {name}.", seconds: 3.5f);
        }

        private void OnGUI()
        {
            if (_opened || _player == null || !InRange()) return;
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

            float w = 320f;
            float h = 32f;
            float x = (Screen.width - w) / 2f;
            float y = Screen.height * 0.18f;
            GUI.color = new Color(0f, 0f, 0f, 0.55f);
            GUI.DrawTexture(new Rect(x, y, w, h), Texture2D.whiteTexture);
            GUI.color = Color.white;
            GUI.Label(new Rect(x, y + 6, w, h - 6), "[E] Open the chest", _hintStyle);
        }
    }
}
