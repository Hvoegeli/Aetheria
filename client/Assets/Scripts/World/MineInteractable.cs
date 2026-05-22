using System.Collections;
using UnityEngine;
using Aetheria.Quest;
using Aetheria.Save;
using Aetheria.UI;

namespace Aetheria.World
{
    /// <summary>
    /// A one-shot examinable object in the mine (the foreman's satchel, his
    /// body, …). Floats an attention "!" above itself; when the player is in
    /// range and presses E it: speaks a line above the player's head, fires a
    /// quest <see cref="QuestEngine.Notify"/> event, optionally deposits an
    /// item, and optionally plays a "bauble floats up then is collected"
    /// flourish. After use it goes quiet (no marker, no prompt).
    ///
    /// Self-polling, mirroring <see cref="MineEntrance"/> — it does not depend
    /// on <see cref="PlayerInteraction"/> (which only handles NPCs).
    /// </summary>
    public class MineInteractable : MonoBehaviour
    {
        [SerializeField] private float _interactRange = 1.4f;
        [SerializeField] private string _promptText = "[E] Examine";
        [SerializeField] private string _playerLine = "";
        [SerializeField] private string _notifyKind = "";   // e.g. "pickup"
        [SerializeField] private string _notifyId = "";     // e.g. "quest.foremans-satchel"
        [SerializeField] private string _depositItemId = ""; // optional inventory deposit
        [SerializeField] private bool _baubleFlourish = false;
        [SerializeField] private Color _baubleColor = new Color(0.55f, 0.85f, 0.95f);

        private Transform _player;
        private bool _used;
        private GameObject _marker;
        private GUIStyle _hintStyle;

        public void Configure(string promptText, string playerLine, string notifyKind, string notifyId,
            string depositItemId = "", bool baubleFlourish = false)
        {
            _promptText = promptText;
            _playerLine = playerLine;
            _notifyKind = notifyKind;
            _notifyId = notifyId;
            _depositItemId = depositItemId;
            _baubleFlourish = baubleFlourish;
        }

        private void Start()
        {
            PlayerController controller = FindObjectOfType<PlayerController>();
            if (controller != null) _player = controller.transform;
            CreateMarker();
        }

        private void Update()
        {
            if (_used || _player == null) return;
            if (DialoguePanel.Instance != null && DialoguePanel.Instance.IsOpen) return;
            if (!InRange()) return;

            if (Input.GetKeyDown(KeyCode.E)) Interact();
        }

        private bool InRange()
        {
            float sqr = ((Vector2)(_player.position - transform.position)).sqrMagnitude;
            return sqr <= _interactRange * _interactRange;
        }

        private void Interact()
        {
            _used = true;
            if (_marker != null) _marker.SetActive(false);

            if (!string.IsNullOrEmpty(_playerLine))
                PlayerTextBubble.Show(_player, _playerLine, seconds: 4f);

            if (!string.IsNullOrEmpty(_depositItemId))
                SaveRepository.Instance.AddItem(_depositItemId);

            if (_baubleFlourish)
                StartCoroutine(BaubleFloat());

            if (!string.IsNullOrEmpty(_notifyKind) && !string.IsNullOrEmpty(_notifyId))
                QuestEngine.Notify(_notifyKind, _notifyId);
        }

        private IEnumerator BaubleFloat()
        {
            GameObject bauble = new GameObject("Bauble");
            bauble.transform.SetParent(_player, worldPositionStays: false);
            bauble.transform.localPosition = new Vector3(0f, 1.0f, 0f);
            SpriteRenderer sr = bauble.AddComponent<SpriteRenderer>();
            sr.sprite = MakeBaubleSprite(_baubleColor);
            sr.sortingOrder = 10001;

            const float dur = 1.6f;
            float t = 0f;
            while (t < dur)
            {
                t += Time.deltaTime;
                float k = t / dur;
                bauble.transform.localPosition = new Vector3(0f, 1.0f + k * 0.6f, 0f);
                Color c = sr.color;
                c.a = 1f - Mathf.Clamp01((k - 0.6f) / 0.4f);
                sr.color = c;
                yield return null;
            }
            Destroy(bauble);
        }

        private void CreateMarker()
        {
            _marker = new GameObject("Marker");
            _marker.transform.SetParent(transform, worldPositionStays: false);
            _marker.transform.localPosition = new Vector3(0f, 1.1f, 0f);
            SpriteRenderer sr = _marker.AddComponent<SpriteRenderer>();
            sr.sprite = MakeExclamationSprite();
            sr.sortingOrder = 9000;
            _marker.AddComponent<MarkerBob>();
        }

        private void OnGUI()
        {
            if (_used || _player == null || !InRange()) return;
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
            GUI.Label(new Rect(x, y + 6, w, h - 6), _promptText, _hintStyle);
        }

        // --- procedural placeholder sprites (replaced by art pass later) ---

        private static Sprite MakeExclamationSprite()
        {
            int w = 8, h = 16;
            Texture2D tex = NewTex(w, h);
            Color[] px = new Color[w * h];
            Color yellow = new Color(1f, 0.85f, 0.15f);
            // Vertical bar (top), gap, dot (bottom).
            for (int y = 5; y < 15; y++) for (int x = 3; x < 5; x++) px[y * w + x] = yellow;
            for (int x = 3; x < 5; x++) { px[1 * w + x] = yellow; px[2 * w + x] = yellow; }
            Outline(px, w, h, new Color(0.15f, 0.10f, 0f, 1f));
            tex.SetPixels(px); tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0f), 32);
        }

        private static Sprite MakeBaubleSprite(Color color)
        {
            int w = 12, h = 12;
            Texture2D tex = NewTex(w, h);
            Color[] px = new Color[w * h];
            float cx = w / 2f, cy = h / 2f, r = 4.5f;
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    float d = Mathf.Sqrt((x + 0.5f - cx) * (x + 0.5f - cx) + (y + 0.5f - cy) * (y + 0.5f - cy));
                    if (d <= r) px[y * w + x] = (d < r * 0.5f) ? color + new Color(0.2f, 0.2f, 0.2f, 0f) : color;
                }
            Outline(px, w, h, new Color(0.05f, 0.08f, 0.10f, 1f));
            tex.SetPixels(px); tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 32);
        }

        private static Texture2D NewTex(int w, int h)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, mipChain: false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
            };
            return tex;
        }

        private static void Outline(Color[] px, int w, int h, Color outline)
        {
            Color[] copy = (Color[])px.Clone();
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    if (copy[y * w + x].a > 0.01f) continue;
                    for (int dy = -1; dy <= 1; dy++)
                        for (int dx = -1; dx <= 1; dx++)
                        {
                            int nx = x + dx, ny = y + dy;
                            if (nx < 0 || ny < 0 || nx >= w || ny >= h) continue;
                            if (copy[ny * w + nx].a > 0.01f) { px[y * w + x] = outline; goto next; }
                        }
                    next:;
                }
        }
    }

    /// <summary>Gentle vertical bob for an attention marker.</summary>
    public class MarkerBob : MonoBehaviour
    {
        private Vector3 _base;
        private void Start() => _base = transform.localPosition;
        private void Update()
        {
            transform.localPosition = _base + new Vector3(0f, Mathf.Sin(Time.time * 3f) * 0.08f, 0f);
        }
    }
}
