using UnityEngine;

namespace Aetheria.World
{
    /// <summary>
    /// A short-lived line of world-space text that appears above an anchor
    /// (usually the player's head) and auto-destroys after a few seconds.
    /// Placeholder presentation: a white <see cref="TextMesh"/> with a dark
    /// drop-shadow copy behind it. Replace with a proper speech-bubble UI when
    /// the dialogue art pass lands.
    /// </summary>
    public class PlayerTextBubble : MonoBehaviour
    {
        private float _dieAt;

        public static void Show(Transform anchor, string text, float seconds = 3.5f, float worldYOffset = 1.4f)
        {
            if (anchor == null || string.IsNullOrEmpty(text)) return;

            GameObject root = new GameObject("PlayerTextBubble");
            root.transform.SetParent(anchor, worldPositionStays: false);
            root.transform.localPosition = new Vector3(0f, worldYOffset, 0f);

            // Drop shadow first (behind), then the white text on top.
            CreateLabel(root.transform, new Vector3(0.03f, -0.03f, 0f), new Color(0f, 0f, 0f, 0.85f), sortingOrder: 9999);
            CreateLabel(root.transform, Vector3.zero, Color.white, sortingOrder: 10000);

            foreach (TextMesh tm in root.GetComponentsInChildren<TextMesh>()) tm.text = text;

            PlayerTextBubble bubble = root.AddComponent<PlayerTextBubble>();
            bubble._dieAt = Time.time + seconds;
        }

        private static void CreateLabel(Transform parent, Vector3 localOffset, Color color, int sortingOrder)
        {
            GameObject go = new GameObject("Label");
            go.transform.SetParent(parent, worldPositionStays: false);
            go.transform.localPosition = localOffset;

            TextMesh tm = go.AddComponent<TextMesh>();
            // Unity 2022 assigns no implicit TextMesh font; without an explicit
            // font (and its material) the text renders blank at runtime.
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font != null) tm.font = font;
            tm.characterSize = 0.08f;
            tm.fontSize = 64;
            tm.anchor = TextAnchor.LowerCenter;
            tm.alignment = TextAlignment.Center;
            tm.color = color;

            MeshRenderer mr = go.GetComponent<MeshRenderer>();
            if (font != null) mr.sharedMaterial = font.material;
            mr.sortingLayerName = "Default";
            mr.sortingOrder = sortingOrder;
        }

        private void Update()
        {
            if (Time.time >= _dieAt) Destroy(gameObject);
        }
    }
}
