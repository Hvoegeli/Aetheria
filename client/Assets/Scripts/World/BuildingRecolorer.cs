using UnityEngine;

namespace Aetheria.World
{
    /// <summary>
    /// Pixel-remaps a warm-thatch dankey44 building sprite into Stonecradle's
    /// stone-walled, slate-roofed, wood-accented palette. Classifies each
    /// source pixel by HSV bucket: yellow→slate, light-warm→stone, dark-warm→
    /// wood, near-black→outline. Source texture must be marked Readable in
    /// its TextureImporter (handled by EnableDankeyBuildingReadability).
    /// </summary>
    public static class BuildingRecolorer
    {
        public struct Palette
        {
            public Color Stone;
            public Color StoneShadow;
            public Color Slate;
            public Color SlateShadow;
            public Color Wood;
            public Color WoodShadow;
        }

        public static Palette DefaultPalette() => new Palette
        {
            Stone       = new Color(0.62f, 0.60f, 0.58f),
            StoneShadow = new Color(0.42f, 0.40f, 0.38f),
            Slate       = new Color(0.34f, 0.36f, 0.44f),
            SlateShadow = new Color(0.22f, 0.24f, 0.32f),
            Wood        = new Color(0.34f, 0.22f, 0.14f),
            WoodShadow  = new Color(0.20f, 0.13f, 0.08f),
        };

        public static Sprite Recolor(Sprite source, Palette palette)
        {
            if (source == null) return null;
            Texture2D srcTex = source.texture;
            if (!srcTex.isReadable)
            {
                Debug.LogWarning($"[BuildingRecolorer] Texture '{srcTex.name}' is not readable. Returning original sprite. " +
                                 "Run Aetheria > Make Building Textures Readable, or wait for the auto-importer pass.");
                return source;
            }

            Rect rect = source.textureRect;
            int x0 = (int)rect.x;
            int y0 = (int)rect.y;
            int w  = (int)rect.width;
            int h  = (int)rect.height;

            Color[] src = srcTex.GetPixels(x0, y0, w, h);
            Color[] dst = new Color[src.Length];

            for (int i = 0; i < src.Length; i++)
            {
                Color c = src[i];
                if (c.a < 0.01f) { dst[i] = Color.clear; continue; }

                Color.RGBToHSV(c, out float hue, out float sat, out float val);

                // Outline / very dark — preserve as near-black.
                if (val < 0.18f)
                {
                    dst[i] = new Color(0.05f, 0.05f, 0.07f, c.a);
                    continue;
                }

                // Yellow thatch: saturated yellow-orange, moderate-to-high value.
                if (sat > 0.32f && hue >= 0.06f && hue <= 0.20f && val > 0.45f)
                {
                    Color slate = val > 0.62f ? palette.Slate : palette.SlateShadow;
                    dst[i] = new Color(slate.r, slate.g, slate.b, c.a);
                    continue;
                }

                // Wood: warm brown — saturated low-value warm.
                if (sat > 0.20f && hue >= 0.02f && hue <= 0.15f && val < 0.62f)
                {
                    Color wood = val > 0.42f ? palette.Wood : palette.WoodShadow;
                    dst[i] = new Color(wood.r, wood.g, wood.b, c.a);
                    continue;
                }

                // Walls: light, low-saturation warm → stone.
                if (val > 0.55f)
                {
                    Color stone = val > 0.78f ? palette.Stone : palette.StoneShadow;
                    dst[i] = new Color(stone.r, stone.g, stone.b, c.a);
                    continue;
                }

                // Mid-tone fallback → stone shadow.
                dst[i] = new Color(palette.StoneShadow.r, palette.StoneShadow.g, palette.StoneShadow.b, c.a);
            }

            Texture2D outTex = new Texture2D(w, h, TextureFormat.RGBA32, mipChain: false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
            };
            outTex.SetPixels(dst);
            outTex.Apply();

            // Preserve original pivot (in normalised 0..1 sprite-rect coords)
            // and pixels-per-unit so the recolored sprite drops in seamlessly.
            return Sprite.Create(outTex, new Rect(0, 0, w, h),
                new Vector2(source.pivot.x / w, source.pivot.y / h),
                source.pixelsPerUnit);
        }
    }
}
