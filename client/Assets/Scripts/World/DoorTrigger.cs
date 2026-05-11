using UnityEngine;
using Aetheria.UI;

namespace Aetheria.World
{
    /// <summary>
    /// A door / entry trigger on a building. When the player is within range,
    /// shows "[E] Enter <BuildingName>" prompt. On E, transitions to the
    /// configured interior scene via <see cref="SceneTransition.EnterInterior"/>.
    /// Inverse for the door inside an interior — see <see cref="ExitDoorTrigger"/>.
    /// </summary>
    public class DoorTrigger : MonoBehaviour
    {
        [SerializeField] private string _buildingName = "Building";
        [SerializeField] private string _interiorSceneName = "Inn";
        [SerializeField] private float _interactRange = 1.2f;

        private Transform _player;
        private GUIStyle _hintStyle;

        public void Configure(string buildingName, string interiorSceneName, float interactRange = 1.2f)
        {
            _buildingName = buildingName;
            _interiorSceneName = interiorSceneName;
            _interactRange = interactRange;
        }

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
                SceneTransition.EnterInterior(_interiorSceneName, _player.position);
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

            string hint = $"[E] Enter {_buildingName}";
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

    /// <summary>
    /// The exit door inside an interior scene. When the player approaches and
    /// presses E, returns them to the village scene at the position they
    /// entered from.
    /// </summary>
    public class ExitDoorTrigger : MonoBehaviour
    {
        [SerializeField] private float _interactRange = 1.2f;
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
            float sqr = ((Vector2)(_player.position - transform.position)).sqrMagnitude;
            if (sqr > _interactRange * _interactRange) return;

            if (Input.GetKeyDown(KeyCode.E))
            {
                SceneTransition.ExitToVillage();
            }
        }

        private void OnGUI()
        {
            if (_player == null) return;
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

            float w = 320f;
            float h = 32f;
            float x = (Screen.width - w) / 2f;
            float y = Screen.height * 0.18f;

            GUI.color = new Color(0f, 0f, 0f, 0.55f);
            GUI.DrawTexture(new Rect(x, y, w, h), Texture2D.whiteTexture);
            GUI.color = Color.white;
            GUI.Label(new Rect(x, y + 6, w, h - 6), "[E] Leave", _hintStyle);
        }
    }
}
