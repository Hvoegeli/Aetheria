using UnityEngine;

namespace Aetheria.World
{
    /// <summary>
    /// Procedural multi-part character builder. Creates a humanoid GameObject
    /// hierarchy (body, head, hair, arms, legs) with SpriteRenderers and a
    /// WalkAnimator wired up. Used by SceneBootstrap for the player and NPC
    /// placeholders. Smoke-test only — replace with proper sprites when
    /// contractor art lands.
    /// </summary>
    public static class CharacterBuilder
    {
        public struct Palette
        {
            public Color Skin;
            public Color Tunic;
            public Color Trousers;
            public Color Hair;
        }

        public static Palette DefaultPalette => new Palette
        {
            Skin = new Color(0.92f, 0.78f, 0.62f),
            Tunic = new Color(0.75f, 0.45f, 0.20f),
            Trousers = new Color(0.30f, 0.22f, 0.18f),
            Hair = new Color(0.25f, 0.18f, 0.12f),
        };

        public struct CharacterRefs
        {
            public GameObject Root;
            public Transform Body;
            public Transform ArmLeft;
            public Transform ArmRight;
            public Transform LegLeft;
            public Transform LegRight;
        }

        public static CharacterRefs Build(string name, Vector3 worldPos, Palette palette, int spritePixelsPerUnit)
        {
            GameObject root = new GameObject(name);
            root.transform.position = worldPos;

            Transform body = AttachLimb(root.transform, "Body", new Vector3(0f, 0f, 0f),
                new Vector2(0.30f, 0.45f), palette.Tunic, sortingOrder: 11, pivotY: 0.5f, spritePixelsPerUnit);

            AttachLimb(body, "Head", new Vector3(0f, 0.32f, 0f), new Vector2(0.26f, 0.26f),
                palette.Skin, sortingOrder: 14, pivotY: 0.5f, spritePixelsPerUnit);
            AttachLimb(body, "Hair", new Vector3(0f, 0.40f, 0f), new Vector2(0.28f, 0.10f),
                palette.Hair, sortingOrder: 15, pivotY: 0.5f, spritePixelsPerUnit);

            Transform armLeft = AttachLimb(body, "ArmLeft", new Vector3(-0.16f, 0.14f, 0f),
                new Vector2(0.07f, 0.30f), palette.Tunic, sortingOrder: 12, pivotY: 1f, spritePixelsPerUnit);
            Transform armRight = AttachLimb(body, "ArmRight", new Vector3(0.16f, 0.14f, 0f),
                new Vector2(0.07f, 0.30f), palette.Tunic, sortingOrder: 12, pivotY: 1f, spritePixelsPerUnit);
            Transform legLeft = AttachLimb(body, "LegLeft", new Vector3(-0.07f, -0.22f, 0f),
                new Vector2(0.09f, 0.30f), palette.Trousers, sortingOrder: 10, pivotY: 1f, spritePixelsPerUnit);
            Transform legRight = AttachLimb(body, "LegRight", new Vector3(0.07f, -0.22f, 0f),
                new Vector2(0.09f, 0.30f), palette.Trousers, sortingOrder: 10, pivotY: 1f, spritePixelsPerUnit);

            return new CharacterRefs
            {
                Root = root,
                Body = body,
                ArmLeft = armLeft,
                ArmRight = armRight,
                LegLeft = legLeft,
                LegRight = legRight,
            };
        }

        private static Transform AttachLimb(Transform parent, string name, Vector3 localPos,
            Vector2 sizeWorld, Color color, int sortingOrder, float pivotY, int spritePixelsPerUnit)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, worldPositionStays: false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = Quaternion.identity;
            go.transform.localScale = Vector3.one;

            SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
            int w = Mathf.Max(2, Mathf.RoundToInt(sizeWorld.x * spritePixelsPerUnit));
            int h = Mathf.Max(2, Mathf.RoundToInt(sizeWorld.y * spritePixelsPerUnit));
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, mipChain: false);
            tex.filterMode = FilterMode.Point;
            tex.wrapMode = TextureWrapMode.Clamp;
            Color[] pixels = new Color[w * h];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = color;
            tex.SetPixels(pixels);
            tex.Apply();
            renderer.sprite = Sprite.Create(tex, new Rect(0, 0, w, h),
                new Vector2(0.5f, pivotY), spritePixelsPerUnit);
            renderer.sortingOrder = sortingOrder;

            return go.transform;
        }
    }
}
