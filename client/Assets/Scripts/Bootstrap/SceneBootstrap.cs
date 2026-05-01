using UnityEngine;
using Aetheria.World;

namespace Aetheria.Bootstrap
{
    /// <summary>
    /// Builds a placeholder Stonecradle-ish scene at runtime so we can confirm
    /// "scripts compile, sprites render, input works, camera follows" without
    /// any Editor scene-graph wiring. Replace with proper sprite assets via
    /// TASK-0004 (Stonecradle painted scene). Smoke test only — not shipped.
    /// </summary>
    public class SceneBootstrap : MonoBehaviour
    {
        [SerializeField] private int _spritePixelsPerUnit = 32;

        private void Awake()
        {
            BuildSky();
            BuildMountains();
            BuildVillageSilhouette();
            BuildChimneySmoke();
            BuildNPCs();
            GameObject player = BuildPlayer();
            ConfigureMainCamera(player.transform);
            ApplyLightsIfURP();
        }

        private void BuildSky()
        {
            Color top = new Color(0.30f, 0.36f, 0.46f);
            Color mid = new Color(0.55f, 0.50f, 0.55f);
            Color bottom = new Color(0.92f, 0.66f, 0.55f);
            CreateGradientQuad("Sky", new Vector2(40f, 22f), new Vector3(0f, 1f, 5f), top, mid, bottom, sortingOrder: -100);
        }

        private void BuildMountains()
        {
            Color farthest = new Color(0.50f, 0.52f, 0.58f);
            Color far = new Color(0.42f, 0.45f, 0.50f);
            Color near = new Color(0.28f, 0.30f, 0.35f);

            CreateTriangleSilhouette("Mountain-Farthest-Centre", new Vector3(0f, 1.8f, 4.5f), 18f, 9f, farthest, sortingOrder: -90);
            CreateTriangleSilhouette("MountainFar-Left", new Vector3(-7f, 1f, 4f), 14f, 7f, far, sortingOrder: -80);
            CreateTriangleSilhouette("MountainFar-Right", new Vector3(8f, 1.5f, 4f), 16f, 8.5f, far, sortingOrder: -80);
            CreateTriangleSilhouette("MountainNear-Left", new Vector3(-4f, -0.5f, 3f), 10f, 5f, near, sortingOrder: -60);
            CreateTriangleSilhouette("MountainNear-Right", new Vector3(5f, -0.3f, 3f), 11f, 5.5f, near, sortingOrder: -60);
        }

        private void BuildVillageSilhouette()
        {
            Color village = new Color(0.18f, 0.20f, 0.24f);
            CreateColoredQuad("Building-Inn-Left", new Vector2(2.4f, 2.0f), new Vector3(-2.5f, -2.3f, 2f), village, sortingOrder: -40);
            CreateColoredQuad("Building-Centre-Shrine", new Vector2(1.8f, 3.4f), new Vector3(0f, -1.6f, 2f), village, sortingOrder: -40);
            CreateColoredQuad("Building-Forge-Right", new Vector2(2.0f, 1.8f), new Vector3(2.4f, -2.4f, 2f), village, sortingOrder: -40);

            Color roof = new Color(0.10f, 0.12f, 0.14f);
            CreateTriangleSilhouette("Roof-Inn", new Vector3(-2.5f, -1.3f, 1.9f), 2.6f, 0.7f, roof, sortingOrder: -39);
            CreateTriangleSilhouette("Roof-Shrine", new Vector3(0f, 0.1f, 1.9f), 2.0f, 0.9f, roof, sortingOrder: -39);
            CreateTriangleSilhouette("Roof-Forge", new Vector3(2.4f, -1.5f, 1.9f), 2.2f, 0.6f, roof, sortingOrder: -39);

            Color shrineBell = new Color(0.55f, 0.62f, 0.65f);
            CreateColoredQuad("Shrine-Bell", new Vector2(0.35f, 0.45f), new Vector3(0f, -0.2f, 1.8f), shrineBell, sortingOrder: -38);

            Color ground = new Color(0.15f, 0.13f, 0.12f);
            CreateColoredQuad("Ground", new Vector2(40f, 4f), new Vector3(0f, -5f, 1f), ground, sortingOrder: -30);

            Color frostLine = new Color(0.65f, 0.68f, 0.74f, 0.4f);
            CreateColoredQuad("Frost-Glint", new Vector2(40f, 0.06f), new Vector3(0f, -3.05f, 0.9f), frostLine, sortingOrder: -29);
        }

        private void BuildChimneySmoke()
        {
            Color smoke = new Color(0.78f, 0.78f, 0.80f, 0.35f);
            CreateColoredQuad("Smoke-Inn", new Vector2(0.55f, 1.6f), new Vector3(-2.0f, -0.2f, 1.85f), smoke, sortingOrder: -38);
            CreateColoredQuad("Smoke-Shrine", new Vector2(0.45f, 1.2f), new Vector3(0.4f, 1.4f, 1.85f), smoke, sortingOrder: -38);
            CreateColoredQuad("Smoke-Forge", new Vector2(0.65f, 2.2f), new Vector3(2.1f, -0.1f, 1.85f), smoke, sortingOrder: -38);
        }

        private void BuildNPCs()
        {
            CharacterBuilder.Palette innkeeper = new CharacterBuilder.Palette
            {
                Skin = new Color(0.92f, 0.78f, 0.62f),
                Tunic = new Color(0.55f, 0.20f, 0.18f),
                Trousers = new Color(0.35f, 0.28f, 0.22f),
                Hair = new Color(0.85f, 0.72f, 0.45f),
            };
            CharacterBuilder.Build("NPC-Innkeeper-Edda", new Vector3(-2.0f, -3.4f, 0f), innkeeper, _spritePixelsPerUnit);

            CharacterBuilder.Palette smith = new CharacterBuilder.Palette
            {
                Skin = new Color(0.78f, 0.62f, 0.48f),
                Tunic = new Color(0.20f, 0.20f, 0.22f),
                Trousers = new Color(0.18f, 0.16f, 0.14f),
                Hair = new Color(0.28f, 0.22f, 0.18f),
            };
            CharacterBuilder.Build("NPC-Smith-Halgrim", new Vector3(2.8f, -3.4f, 0f), smith, _spritePixelsPerUnit);

            CharacterBuilder.Palette priestess = new CharacterBuilder.Palette
            {
                Skin = new Color(0.92f, 0.80f, 0.66f),
                Tunic = new Color(0.45f, 0.45f, 0.55f),
                Trousers = new Color(0.30f, 0.30f, 0.38f),
                Hair = new Color(0.95f, 0.92f, 0.88f),
            };
            CharacterBuilder.Build("NPC-Priestess-Aoife", new Vector3(0.4f, -3.4f, 0f), priestess, _spritePixelsPerUnit);
        }

        private GameObject BuildPlayer()
        {
            CharacterBuilder.CharacterRefs character = CharacterBuilder.Build(
                "Player", new Vector3(0f, -3f, 0f), CharacterBuilder.DefaultPalette, _spritePixelsPerUnit);

            PlayerController controller = character.Root.AddComponent<PlayerController>();
            WalkAnimator animator = character.Root.AddComponent<WalkAnimator>();
            animator.Wire(controller, character.Body, character.ArmLeft, character.ArmRight, character.LegLeft, character.LegRight);

            return character.Root;
        }

        private void ConfigureMainCamera(Transform target)
        {
            Camera cam = Camera.main;
            if (cam == null)
            {
                GameObject camGo = new GameObject("Main Camera");
                camGo.tag = "MainCamera";
                cam = camGo.AddComponent<Camera>();
            }
            cam.orthographic = true;
            cam.orthographicSize = 4.5f;
            cam.backgroundColor = new Color(0.08f, 0.09f, 0.12f);

            CameraFollow2D follow = cam.GetComponent<CameraFollow2D>();
            if (follow == null) follow = cam.gameObject.AddComponent<CameraFollow2D>();
            follow.SetTarget(target);
        }

        private void ApplyLightsIfURP()
        {
            SceneLights lights = gameObject.AddComponent<SceneLights>();
            lights.TryApply();
        }

        // --- sprite factory helpers ---

        private void CreateColoredQuad(string name, Vector2 size, Vector3 position, Color color, int sortingOrder)
        {
            GameObject go = new GameObject(name);
            go.transform.position = position;

            SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = CreateColoredSprite(
                Mathf.RoundToInt(size.x * _spritePixelsPerUnit),
                Mathf.RoundToInt(size.y * _spritePixelsPerUnit),
                color);
            renderer.sortingOrder = sortingOrder;
        }

        private void CreateGradientQuad(string name, Vector2 size, Vector3 position, Color top, Color mid, Color bottom, int sortingOrder)
        {
            GameObject go = new GameObject(name);
            go.transform.position = position;

            int width = Mathf.RoundToInt(size.x * _spritePixelsPerUnit);
            int height = Mathf.RoundToInt(size.y * _spritePixelsPerUnit);

            Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, mipChain: false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;
            Color[] pixels = new Color[width * height];
            for (int y = 0; y < height; y++)
            {
                float t = (float)y / Mathf.Max(1, height - 1);
                Color row = t < 0.5f ? Color.Lerp(bottom, mid, t * 2f) : Color.Lerp(mid, top, (t - 0.5f) * 2f);
                for (int x = 0; x < width; x++)
                {
                    pixels[y * width + x] = row;
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();

            SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = Sprite.Create(tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), _spritePixelsPerUnit);
            renderer.sortingOrder = sortingOrder;
        }

        private void CreateTriangleSilhouette(string name, Vector3 position, float baseWidth, float height, Color color, int sortingOrder)
        {
            GameObject go = new GameObject(name);
            go.transform.position = position;

            int w = Mathf.RoundToInt(baseWidth * _spritePixelsPerUnit);
            int h = Mathf.RoundToInt(height * _spritePixelsPerUnit);

            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, mipChain: false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;
            Color[] pixels = new Color[w * h];
            Color clear = new Color(0f, 0f, 0f, 0f);
            for (int y = 0; y < h; y++)
            {
                float ty = (float)y / Mathf.Max(1, h - 1);
                int halfFill = Mathf.RoundToInt((1f - ty) * (w / 2f));
                int leftEdge = (w / 2) - halfFill;
                int rightEdge = (w / 2) + halfFill;
                for (int x = 0; x < w; x++)
                {
                    pixels[y * w + x] = (x >= leftEdge && x <= rightEdge) ? color : clear;
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();

            SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0f), _spritePixelsPerUnit);
            renderer.sortingOrder = sortingOrder;
        }

        private Sprite CreateColoredSprite(int width, int height, Color color)
        {
            Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, mipChain: false);
            tex.filterMode = FilterMode.Point;
            tex.wrapMode = TextureWrapMode.Clamp;
            Color[] pixels = new Color[width * height];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = color;
            tex.SetPixels(pixels);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), _spritePixelsPerUnit);
        }
    }
}
