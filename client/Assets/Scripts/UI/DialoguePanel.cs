using UnityEngine;
using Aetheria.Quest;

namespace Aetheria.UI
{
    /// <summary>
    /// Bottom-of-screen dialogue panel using Unity IMGUI. Singleton-style.
    /// Space advances; on the last line, if a quest is pending, swap to an
    /// [Y] Accept / [N] Decline prompt. Toast notification surfaces
    /// "Quest Accepted: ..." for ~2.5 seconds. Smoke-test only — replace with
    /// proper UGUI / TMP dialogue UI when art lands.
    /// </summary>
    public class DialoguePanel : MonoBehaviour
    {
        private static DialoguePanel _instance;
        public static DialoguePanel Instance => _instance;

        private string _speaker;
        private string[] _lines;
        private int _index;
        private bool _open;

        private string _pendingQuestId;
        private string _pendingQuestTitle;
        private bool _showingQuestPrompt;

        private string _toastMessage;
        private float _toastUntilTime;

        public bool IsOpen => _open || _showingQuestPrompt;

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
        }

        public void Show(string speaker, string[] lines, string questId = null, string questTitle = null)
        {
            if (lines == null || lines.Length == 0) return;
            _speaker = speaker;
            _lines = lines;
            _index = 0;
            _open = true;
            _pendingQuestId = questId;
            _pendingQuestTitle = questTitle;
            _showingQuestPrompt = false;
        }

        public void Advance()
        {
            if (!_open) return;
            _index++;
            if (_index >= _lines.Length)
            {
                if (!string.IsNullOrEmpty(_pendingQuestId))
                {
                    _open = false;
                    _showingQuestPrompt = true;
                }
                else
                {
                    Close();
                }
            }
        }

        public void Close()
        {
            _open = false;
            _showingQuestPrompt = false;
            _speaker = null;
            _lines = null;
            _index = 0;
            _pendingQuestId = null;
            _pendingQuestTitle = null;
        }

        public void ShowToast(string message, float seconds = 2.5f)
        {
            _toastMessage = message;
            _toastUntilTime = Time.unscaledTime + seconds;
        }

        private void Update()
        {
            if (_open)
            {
                if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
                {
                    Advance();
                }
            }
            else if (_showingQuestPrompt)
            {
                if (Input.GetKeyDown(KeyCode.Y))
                {
                    string qid = _pendingQuestId;
                    string qtitle = _pendingQuestTitle;
                    QuestEngine.Accept(qid);
                    Close();
                    ShowToast($"Quest Accepted: {qtitle}");
                }
                else if (Input.GetKeyDown(KeyCode.N) || Input.GetKeyDown(KeyCode.Escape))
                {
                    Close();
                }
            }
        }

        private void OnGUI()
        {
            if (_open) DrawDialoguePanel();
            else if (_showingQuestPrompt) DrawQuestPrompt();

            if (!string.IsNullOrEmpty(_toastMessage))
            {
                if (Time.unscaledTime < _toastUntilTime)
                {
                    DrawToast();
                }
                else
                {
                    _toastMessage = null;
                }
            }
        }

        private void DrawDialoguePanel()
        {
            int panelHeight = 120;
            int padding = 16;
            float w = Screen.width - padding * 2f;
            float h = panelHeight;
            float x = padding;
            float y = Screen.height - panelHeight - padding;

            GUI.color = new Color(0f, 0f, 0f, 0.78f);
            GUI.DrawTexture(new Rect(x, y, w, h), Texture2D.whiteTexture);
            GUI.color = Color.white;

            GUIStyle nameStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 18,
                fontStyle = FontStyle.Bold,
                normal = { textColor = new Color(0.95f, 0.85f, 0.55f) },
            };
            GUIStyle lineStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 16,
                wordWrap = true,
                normal = { textColor = Color.white },
            };
            GUIStyle hintStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 12,
                normal = { textColor = new Color(0.7f, 0.7f, 0.7f) },
                alignment = TextAnchor.MiddleRight,
            };

            GUI.Label(new Rect(x + 16, y + 12, w - 32, 24), _speaker, nameStyle);
            GUI.Label(new Rect(x + 16, y + 40, w - 32, h - 56), _lines[_index], lineStyle);
            GUI.Label(new Rect(x + 16, y + h - 24, w - 32, 16), "[Space] continue", hintStyle);
        }

        private void DrawQuestPrompt()
        {
            int panelHeight = 120;
            int padding = 16;
            float w = Screen.width - padding * 2f;
            float h = panelHeight;
            float x = padding;
            float y = Screen.height - panelHeight - padding;

            GUI.color = new Color(0.05f, 0.08f, 0.15f, 0.92f);
            GUI.DrawTexture(new Rect(x, y, w, h), Texture2D.whiteTexture);
            GUI.color = Color.white;

            GUIStyle titleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 18,
                fontStyle = FontStyle.Bold,
                normal = { textColor = new Color(0.95f, 0.78f, 0.45f) },
            };
            GUIStyle bodyStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 16,
                normal = { textColor = Color.white },
            };
            GUIStyle hintStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 13,
                normal = { textColor = new Color(0.85f, 0.85f, 0.85f) },
            };

            GUI.Label(new Rect(x + 16, y + 12, w - 32, 24), $"Quest offered: {_pendingQuestTitle}", titleStyle);
            GUI.Label(new Rect(x + 16, y + 44, w - 32, 24), "Will you accept this contract?", bodyStyle);
            GUI.Label(new Rect(x + 16, y + h - 28, w - 32, 20), "[Y] Accept     [N] Decline", hintStyle);
        }

        private void DrawToast()
        {
            float w = 420f;
            float h = 44f;
            float x = (Screen.width - w) / 2f;
            float y = 60f;

            GUI.color = new Color(0.05f, 0.10f, 0.05f, 0.92f);
            GUI.DrawTexture(new Rect(x, y, w, h), Texture2D.whiteTexture);
            GUI.color = Color.white;

            GUIStyle s = new GUIStyle(GUI.skin.label)
            {
                fontSize = 16,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = new Color(0.85f, 1f, 0.75f) },
            };
            GUI.Label(new Rect(x, y + 4, w, h - 4), _toastMessage, s);
        }
    }
}
