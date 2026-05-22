using UnityEngine;

namespace Aetheria.World
{
    /// <summary>
    /// Generates procedural placeholder isometric sprites at runtime: diamond
    /// floor tiles, 3/4-view wall blocks, simple pixel-art-feel characters.
    /// All sprites use Point filtering for crisp pixel-art appearance and
    /// noise-jittered colours for a hand-painted-tile feel. Replace with real
    /// pixel-art assets when contractor sheets land.
    /// </summary>
    public static class IsometricSpriteFactory
    {
        // Standard 2:1 isometric ratio. Tile is 64x32 px at 32 PPU = 2x1 world units.
        public const int TileWidthPx = 64;
        public const int TileHeightPx = 32;
        public const int Ppu = 32;

        /// <summary>
        /// Diamond cobblestone path tile: clusters of small irregular stones
        /// with mortar shadow, suitable for Stonecradle's main path. Pivot
        /// centred. Reads as packed cobbles, not flat dirt.
        /// </summary>
        public static Sprite CreateCobbleTile(Color stoneColor, Color mortarColor)
        {
            int w = TileWidthPx;
            int h = TileHeightPx;
            Texture2D tex = NewTex(w, h);
            Color[] px = new Color[w * h];
            float halfW = w / 2f;
            float halfH = h / 2f;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float dx = (x + 0.5f - halfW) / halfW;
                    float dy = (y + 0.5f - halfH) / halfH;
                    if (Mathf.Abs(dx) + Mathf.Abs(dy) > 1f) { px[y * w + x] = Color.clear; continue; }

                    // Voronoi-ish cell: pick nearest random anchor on a coarse grid.
                    float cellSize = 5f;
                    int cellX = Mathf.FloorToInt(x / cellSize);
                    int cellY = Mathf.FloorToInt(y / cellSize);
                    float anchorX = cellX * cellSize + Hash01(cellX * 13, cellY * 7) * cellSize;
                    float anchorY = cellY * cellSize + Hash01(cellX * 19, cellY * 23) * cellSize;
                    float dist = Mathf.Sqrt((x - anchorX) * (x - anchorX) + (y - anchorY) * (y - anchorY));

                    bool mortar = dist > cellSize * 0.55f;
                    Color c = mortar ? mortarColor : stoneColor;
                    float jitter = (Hash01(cellX * 31, cellY * 41) - 0.5f) * 0.18f;
                    if (!mortar) c += new Color(jitter, jitter, jitter, 0f);

                    // Subtle radial darkening at tile edges
                    float diamondDist = Mathf.Abs(dx) + Mathf.Abs(dy);
                    if (diamondDist > 0.92f) c *= 0.85f;

                    px[y * w + x] = c;
                }
            }

            tex.SetPixels(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), Ppu);
        }

        /// <summary>
        /// Diamond flagstone tile: 2-4 large flat stones with mortar joints.
        /// Reads as smoother and grander than cobble — used for the shrine
        /// deck and any village square stonework.
        /// </summary>
        public static Sprite CreateFlagstoneTile(Color stoneColor, Color mortarColor)
        {
            int w = TileWidthPx;
            int h = TileHeightPx;
            Texture2D tex = NewTex(w, h);
            Color[] px = new Color[w * h];
            float halfW = w / 2f;
            float halfH = h / 2f;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float dx = (x + 0.5f - halfW) / halfW;
                    float dy = (y + 0.5f - halfH) / halfH;
                    if (Mathf.Abs(dx) + Mathf.Abs(dy) > 1f) { px[y * w + x] = Color.clear; continue; }

                    bool mortarV = Mathf.Abs(x - halfW) < 1.5f;
                    bool mortarH = Mathf.Abs(y - halfH) < 1.5f;
                    bool mortar = mortarV || mortarH;

                    Color c = mortar ? mortarColor : stoneColor;
                    float jitter = (Mathf.PerlinNoise(x * 0.18f, y * 0.18f) - 0.5f) * 0.12f;
                    if (!mortar) c += new Color(jitter, jitter, jitter, 0f);

                    if (Mathf.Abs(dx) + Mathf.Abs(dy) > 0.92f) c *= 0.85f;

                    px[y * w + x] = c;
                }
            }

            tex.SetPixels(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), Ppu);
        }

        /// <summary>
        /// Diamond water tile: cool blue base with two-tone wave dashes.
        /// Reads as still pond water at small scale; tiles together cleanly
        /// for ponds and streams. Pivot centred.
        /// </summary>
        public static Sprite CreateWaterTile(Color deepColor, Color shallowColor, Color highlightColor)
        {
            int w = TileWidthPx;
            int h = TileHeightPx;
            Texture2D tex = NewTex(w, h);
            Color[] px = new Color[w * h];
            float halfW = w / 2f;
            float halfH = h / 2f;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float dx = (x + 0.5f - halfW) / halfW;
                    float dy = (y + 0.5f - halfH) / halfH;
                    float d = Mathf.Abs(dx) + Mathf.Abs(dy);
                    if (d > 1f) { px[y * w + x] = Color.clear; continue; }

                    float n = Mathf.PerlinNoise(x * 0.18f, y * 0.32f);
                    Color c = Color.Lerp(deepColor, shallowColor, n);

                    // Wave dashes — short horizontal highlight strokes spaced
                    // every few rows.
                    bool isWaveRow = (y % 6) == 2 || (y % 6) == 5;
                    int dashOffset = (y / 6) * 7;
                    if (isWaveRow && (((x + dashOffset) % 11) < 3))
                    {
                        c = highlightColor;
                    }

                    if (d > 0.92f) c *= 0.85f;

                    px[y * w + x] = c;
                }
            }

            tex.SetPixels(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), Ppu);
        }

        private static float Hash01(int a, int b)
        {
            unchecked
            {
                int h = a * 374761393 + b * 668265263;
                h = (h ^ (h >> 13)) * 1274126177;
                h = h ^ (h >> 16);
                return ((h & 0x7fffffff) % 10000) / 10000f;
            }
        }

        public static Sprite CreateDiamondTile(Color baseColor, float jitterAmount = 0.06f, float edgeDarken = 0.20f)
        {
            int w = TileWidthPx;
            int h = TileHeightPx;
            Texture2D tex = NewTex(w, h);
            Color[] pixels = new Color[w * h];

            float halfW = w / 2f;
            float halfH = h / 2f;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float dx = (x + 0.5f - halfW) / halfW;
                    float dy = (y + 0.5f - halfH) / halfH;
                    float diamond = Mathf.Abs(dx) + Mathf.Abs(dy);

                    if (diamond > 1f)
                    {
                        pixels[y * w + x] = Color.clear;
                        continue;
                    }

                    float jitter = (Mathf.PerlinNoise(x * 0.18f, y * 0.18f) - 0.5f) * 2f * jitterAmount;
                    Color c = baseColor + new Color(jitter, jitter, jitter, 0f);

                    float edgeProximity = Mathf.SmoothStep(0f, 1f, (diamond - 0.85f) / 0.15f);
                    if (edgeProximity > 0f)
                    {
                        c = Color.Lerp(c, c * (1f - edgeDarken), edgeProximity);
                    }

                    pixels[y * w + x] = c;
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), Ppu);
        }

        /// <summary>
        /// 3/4-view block: top diamond + two side faces (lit + shaded).
        /// Used as a wall / building piece. Pivot at the bottom-centre so the
        /// block "stands on" its tile.
        /// </summary>
        public static Sprite CreateIsometricBlock(Color topColor, Color leftFaceColor, Color rightFaceColor, int blockHeightPx = 48)
        {
            int w = TileWidthPx;
            int h = TileHeightPx + blockHeightPx;
            Texture2D tex = NewTex(w, h);
            Color[] pixels = new Color[w * h];

            float halfW = w / 2f;
            float topHalfH = TileHeightPx / 2f;
            int topBaselineY = blockHeightPx; // y at which the top diamond starts (bottom edge of diamond)

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    if (y >= topBaselineY)
                    {
                        // Top diamond.
                        float dy = (y - topBaselineY + 0.5f - topHalfH) / topHalfH;
                        float dx = (x + 0.5f - halfW) / halfW;
                        float diamond = Mathf.Abs(dx) + Mathf.Abs(dy);
                        if (diamond > 1f)
                        {
                            pixels[y * w + x] = Color.clear;
                            continue;
                        }
                        float jitter = (Mathf.PerlinNoise(x * 0.22f, y * 0.22f) - 0.5f) * 0.08f;
                        Color c = topColor + new Color(jitter, jitter, jitter, 0f);
                        if (diamond > 0.92f) c *= 0.85f;
                        pixels[y * w + x] = c;
                    }
                    else
                    {
                        // Side faces. The two side faces meet at x = halfW with a slope:
                        // bottom edge of left face slopes from (0, 0) up to (halfW, topHalfH).
                        float relX = x + 0.5f;
                        bool isLeftFace = relX < halfW;

                        // Compute the y-cutoff at this x: the bottom of the side face.
                        // For left face: yBottom = 0 + (relX / halfW) * topHalfH ... wait, that's only the top diamond's bottom edge.
                        // Actually the side face extends from the diamond's bottom edge straight DOWN.
                        // Diamond's bottom edge at column x: y = topBaselineY - (1 - |dx|) * topHalfH
                        float dx = (relX - halfW) / halfW;
                        float diamondEdgeY = topBaselineY - (1f - Mathf.Abs(dx)) * topHalfH;
                        if (y >= diamondEdgeY) { /* never reached given outer if; safety */ }

                        if (y > diamondEdgeY)
                        {
                            pixels[y * w + x] = Color.clear;
                            continue;
                        }

                        // Vertical-streak pseudo-stone texture.
                        float streak = (Mathf.PerlinNoise(x * 0.14f, y * 0.06f) - 0.5f) * 0.10f;
                        Color faceColor = isLeftFace ? leftFaceColor : rightFaceColor;
                        Color c = faceColor + new Color(streak, streak, streak, 0f);

                        // Brick-line shading every ~12 px.
                        if (y % 12 == 0) c *= 0.78f;

                        pixels[y * w + x] = c;
                    }
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, TileHeightPx / (float)(2 * h)), Ppu);
        }

        /// <summary>
        /// A large hillside silhouette with a dark cave mouth carved into the
        /// front face. Used for the abandoned-mine entrance — a procedural
        /// stand-in for hand-painted hillside-with-cave art that comes later.
        /// Pivot at bottom-center so it sits on a tile.
        /// </summary>
        public static Sprite CreateHillsideArch(int widthPx, int heightPx, Color hillColor, Color caveColor, int caveWidthPx, int caveHeightPx)
        {
            int w = widthPx;
            int h = heightPx;
            Texture2D tex = NewTex(w, h);
            Color[] pixels = new Color[w * h];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = Color.clear;

            float halfW = w / 2f;
            int caveStartX = (w - caveWidthPx) / 2;
            int caveEndX = caveStartX + caveWidthPx;

            for (int y = 0; y < h; y++)
            {
                float ny = (float)y / Mathf.Max(1, h - 1);
                float widthAtY = Mathf.Sqrt(Mathf.Max(0f, 1f - ny * ny)) * halfW;
                int leftEdge = Mathf.RoundToInt(halfW - widthAtY);
                int rightEdge = Mathf.RoundToInt(halfW + widthAtY);

                for (int x = 0; x < w; x++)
                {
                    if (x < leftEdge || x > rightEdge) continue;

                    bool inCave = false;
                    if (x >= caveStartX && x <= caveEndX && y < caveHeightPx)
                    {
                        float caveCx = (caveStartX + caveEndX) / 2f;
                        float distFromCenter = Mathf.Abs(x - caveCx) / (caveWidthPx / 2f);
                        float caveYFrac = (float)y / Mathf.Max(1, caveHeightPx - 1);
                        bool outsideArch = caveYFrac > 0.65f && distFromCenter > (1f - (caveYFrac - 0.65f) / 0.35f);
                        if (!outsideArch) inCave = true;
                    }

                    if (inCave)
                    {
                        pixels[y * w + x] = caveColor;
                    }
                    else
                    {
                        float jitter = (Mathf.PerlinNoise(x * 0.10f, y * 0.10f) - 0.5f) * 0.08f;
                        Color c = hillColor + new Color(jitter, jitter, jitter, 0f);
                        if (x > halfW) c *= 0.92f;
                        pixels[y * w + x] = c;
                    }
                }
            }

            ApplyOutline(pixels, w, h, new Color(0.05f, 0.05f, 0.07f, 1f));

            tex.SetPixels(pixels);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0f), Ppu);
        }

        /// <summary>
        /// Tiny pixel-art-feel character: ~28x40 px, single sprite, front-facing
        /// 3/4 view. Cape, body, head, eyes, helmet stripe. Pivot at feet so it
        /// sits on a tile cleanly.
        /// </summary>
        public static Sprite CreatePixelCharacter(Color skin, Color tunic, Color trousers, Color cape, Color helmet)
        {
            int w = CharacterWidthPx;
            int h = CharacterHeightPx;
            Texture2D tex = NewTex(w, h);
            Color[] pixels = new Color[w * h];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = Color.clear;

            DrawCharacterBody(pixels, w, skin, tunic, trousers, cape, helmet);
            ApplyOutline(pixels, w, h, new Color(0.05f, 0.05f, 0.07f, 1f));

            tex.SetPixels(pixels);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0f), Ppu);
        }

        /// <summary>
        /// Outfit-aware character: the same base body as the colour overload,
        /// plus a role garment layer (apron / leather apron / robe / belt / mail
        /// / coat). Purely additive — the colour overload above is unchanged, so
        /// existing call sites render identically until they opt in.
        ///
        /// §23: the Priest garment is a plain robe + hood with NO deity
        /// iconography — the pantheon is an open question.
        /// </summary>
        public static Sprite CreatePixelCharacter(VillagerOutfit outfit)
        {
            int w = CharacterWidthPx;
            int h = CharacterHeightPx;
            Texture2D tex = NewTex(w, h);
            Color[] pixels = new Color[w * h];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = Color.clear;

            DrawCharacterBody(pixels, w, outfit.Skin, outfit.Tunic, outfit.Trousers, outfit.Cape, outfit.Accent);
            DrawGarment(pixels, w, outfit);
            ApplyOutline(pixels, w, h, new Color(0.05f, 0.05f, 0.07f, 1f));

            tex.SetPixels(pixels);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0f), Ppu);
        }

        public const int CharacterWidthPx = 28;
        public const int CharacterHeightPx = 40;

        // The base character. Coordinates: 0,0 = bottom-left of a 28x40 sprite.
        private static void DrawCharacterBody(Color[] pixels, int w, Color skin, Color tunic, Color trousers, Color cape, Color helmet)
        {
            // Boots
            FillRect(pixels, w, 9, 0, 4, 3, trousers * 0.6f);
            FillRect(pixels, w, 15, 0, 4, 3, trousers * 0.6f);
            // Trousers
            FillRect(pixels, w, 9, 3, 4, 7, trousers);
            FillRect(pixels, w, 15, 3, 4, 7, trousers);
            // Tunic / torso
            FillRect(pixels, w, 8, 10, 12, 11, tunic);
            // Cape (drapes behind shoulders, off to one side for silhouette)
            FillRect(pixels, w, 6, 8, 4, 14, cape);
            FillRect(pixels, w, 5, 7, 3, 7, cape * 0.8f);
            // Arms
            FillRect(pixels, w, 6, 12, 2, 7, tunic * 0.85f);
            FillRect(pixels, w, 20, 12, 2, 7, tunic * 0.85f);
            // Head
            FillRect(pixels, w, 10, 22, 8, 8, skin);
            // Helmet / hair bar (top bar across head)
            FillRect(pixels, w, 9, 28, 10, 4, helmet);
            FillRect(pixels, w, 9, 27, 10, 1, helmet * 0.7f);
            // Eyes
            pixels[24 * w + 12] = Color.black;
            pixels[24 * w + 15] = Color.black;
        }

        // Paints a role-specific garment over the torso/body. Generic = none.
        private static void DrawGarment(Color[] pixels, int w, VillagerOutfit o)
        {
            Color g = o.Garment;
            switch (o.Role)
            {
                case VillagerRole.Innkeeper:
                    // Apron bib over the front torso + skirt below the belt.
                    FillRect(pixels, w, 10, 3, 8, 12, g);
                    FillRect(pixels, w, 11, 15, 6, 6, g * 0.95f);
                    break;
                case VillagerRole.Smith:
                    // Heavy leather apron, broad and dark, with a bib strap.
                    FillRect(pixels, w, 9, 4, 10, 15, g);
                    FillRect(pixels, w, 12, 19, 4, 2, g * 0.8f);
                    break;
                case VillagerRole.Priest:
                    // Long plain robe to the floor (over trousers) + a hood.
                    FillRect(pixels, w, 8, 0, 12, 12, o.Tunic);
                    FillRect(pixels, w, 9, 26, 10, 7, g);
                    break;
                case VillagerRole.Farmer:
                    // A leather belt line across the tunic.
                    FillRect(pixels, w, 8, 12, 12, 1, g);
                    break;
                case VillagerRole.Guard:
                    // Mail over the torso + simple pauldrons.
                    FillRect(pixels, w, 8, 13, 12, 7, g);
                    FillRect(pixels, w, 6, 18, 4, 2, g * 0.9f);
                    FillRect(pixels, w, 18, 18, 4, 2, g * 0.9f);
                    break;
                case VillagerRole.Merchant:
                    // A long open coat down both sides over the tunic.
                    FillRect(pixels, w, 7, 2, 3, 18, g);
                    FillRect(pixels, w, 18, 2, 3, 18, g);
                    break;
                case VillagerRole.Generic:
                default:
                    break;
            }
        }

        // ---

        private static Texture2D NewTex(int w, int h)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, mipChain: false);
            tex.filterMode = FilterMode.Point;
            tex.wrapMode = TextureWrapMode.Clamp;
            return tex;
        }

        private static void FillRect(Color[] pixels, int w, int x, int y, int rw, int rh, Color c)
        {
            for (int dy = 0; dy < rh; dy++)
            {
                for (int dx = 0; dx < rw; dx++)
                {
                    int px = x + dx;
                    int py = y + dy;
                    if (px < 0 || py < 0 || px >= w) continue;
                    int idx = py * w + px;
                    if (idx < 0 || idx >= pixels.Length) continue;
                    pixels[idx] = c;
                }
            }
        }

        private static void ApplyOutline(Color[] pixels, int w, int h, Color outlineColor)
        {
            Color[] copy = (Color[])pixels.Clone();
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    if (copy[y * w + x].a > 0.01f) continue;
                    bool nb = HasOpaqueNeighbour(copy, w, h, x, y);
                    if (nb) pixels[y * w + x] = outlineColor;
                }
            }
        }

        private static bool HasOpaqueNeighbour(Color[] pixels, int w, int h, int x, int y)
        {
            for (int dy = -1; dy <= 1; dy++)
            {
                for (int dx = -1; dx <= 1; dx++)
                {
                    if (dx == 0 && dy == 0) continue;
                    int nx = x + dx;
                    int ny = y + dy;
                    if (nx < 0 || ny < 0 || nx >= w || ny >= h) continue;
                    if (pixels[ny * w + nx].a > 0.01f) return true;
                }
            }
            return false;
        }
    }
}
