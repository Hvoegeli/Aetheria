using UnityEngine;
using Aetheria.World;
using Aetheria.Save;
using Aetheria.UI;
using Aetheria.Quest;

namespace Aetheria.Bootstrap
{
    /// <summary>
    /// Builds a placeholder Stonecradle-ish *isometric* scene at runtime per
    /// ADR-0007. Loads real pixel-art tiles + buildings from
    /// <c>Assets/Resources/Art/miniature-world/</c> (dankey44's free pack);
    /// falls back to procedural placeholders if any sprite fails to load.
    /// Smoke test only — replace with hand-placed tilemap + commissioned art
    /// via TASK-0004.
    /// </summary>
    public class SceneBootstrap : MonoBehaviour
    {
        private GameObject _player;

        // Resource paths (relative to Assets/Resources/, no .png extension).
        private const string MWTiles = "Art/miniature-world/Tiles/";
        private const string MWHouses = "Art/miniature-world/Outline/Houses/";
        private const string MWObjects = "Art/miniature-world/Outline/Objects/";

        // Procedural characters are 28x40 px — a bit large next to dankey44's
        // 32x32 buildings. Scale down so buildings dwarf NPCs as they should.
        private const float CharacterScale = 0.6f;

        // Buildings scaled up so the painted door is wider than the player
        // sprite, i.e. the character can plausibly walk through it. Pivot is
        // bottom-centre, so scaling keeps the building rooted on its tile.
        private const float BuildingScale = 2.0f;

        private static bool _engineToastsWired;

        private void Awake()
        {
            // One-shot wire: engine events → toast feedback. Engine handlers
            // are static so re-subscribing on every scene reload would
            // double-fire. Without this, the player has no UI signal of
            // quest progress until the journal UI ships.
            if (!_engineToastsWired)
            {
                QuestEngine.OnStageAdvanced += (q, stage) =>
                    DialoguePanel.Instance?.ShowToast($"Quest updated: {stage.objective?.description ?? stage.description}", seconds: 3.5f);
                QuestEngine.OnQuestCompleted += q =>
                    DialoguePanel.Instance?.ShowToast($"Quest Complete: {q.title}", seconds: 4f);
                _engineToastsWired = true;
            }

            BuildMountainBackdrop();
            BuildIsometricFloor();
            BuildBuildings();
            BuildFarm();
            BuildMineEntrance();
            // BuildShrineBell removed 2026-05-02 — procedural sprite read as
            // an unrendered gray rectangle. Restore once a proper bell sprite
            // exists. Bell remains canonical via NPC dialogue.
            BuildProps();
            BuildDecorations();
            BuildNPCs();
            _player = BuildPlayer();
            BuildDialoguePanel();
            ConfigureMainCamera(_player.transform);
            ApplyLightsAndFlicker();
            RestorePlayerPositionFromSave();
        }

        private void OnApplicationQuit() => SavePlayerPosition();
        private void OnApplicationPause(bool paused) { if (paused) SavePlayerPosition(); }

        // --- isometric floor ---

        private void BuildIsometricFloor()
        {
            Sprite grass1 = LoadOrFallbackTile(MWTiles + "Grass Block 1", new Color(0.36f, 0.55f, 0.30f));
            Sprite grass2 = LoadOrFallbackTile(MWTiles + "Grass Block 2", new Color(0.32f, 0.50f, 0.28f));
            Sprite grass1Flowers = LoadOrFallbackTile(MWTiles + "Grass Block 1(flowered)", new Color(0.40f, 0.58f, 0.32f));
            // Stonecradle paths: procedural cobblestone (small irregular stones)
            // for the village trails, flagstone (larger flat slabs) for the
            // shrine deck. Stone-and-slate aesthetic per Harrison 2026-05-02.
            Sprite path = IsometricSpriteFactory.CreateCobbleTile(
                stoneColor:  new Color(0.62f, 0.60f, 0.58f),
                mortarColor: new Color(0.30f, 0.28f, 0.26f));
            Sprite stone = IsometricSpriteFactory.CreateFlagstoneTile(
                stoneColor:  new Color(0.70f, 0.68f, 0.66f),
                mortarColor: new Color(0.32f, 0.30f, 0.28f));

            // Regin's pond: small still-water cluster east of the village,
            // at the foot of the new east mountain backdrop. Per Harrison
            // 2026-05-03 — Regin fishes here.
            Sprite water = IsometricSpriteFactory.CreateWaterTile(
                deepColor:      new Color(0.18f, 0.30f, 0.42f),
                shallowColor:   new Color(0.30f, 0.45f, 0.58f),
                highlightColor: new Color(0.65f, 0.78f, 0.85f));

            Transform floorRoot = new GameObject("Floor").transform;
            floorRoot.SetParent(transform, worldPositionStays: false);

            Sprite wheat = LoadOrFallbackTile(MWTiles + "Wheat tile", new Color(0.78f, 0.66f, 0.30f));

            for (int tx = -12; tx <= 16; tx++)
            {
                for (int ty = -10; ty <= 13; ty++)
                {
                    bool isShrineDeck = Mathf.Abs(tx) <= 1 && Mathf.Abs(ty) <= 1;
                    bool isPath = (tx == 0 && ty >= -7 && ty <= 13) || (ty == 0 && Mathf.Abs(tx) <= 9);
                    bool isFarmZone = tx >= -10 && tx <= -7 && ty >= -5 && ty <= -2;
                    bool isFarmhouseTile = tx == -9 && ty == -3;
                    // Regin's pond: 3x2 cluster at iso (11..13, 0..1).
                    bool isPond = tx >= 11 && tx <= 13 && ty >= 0 && ty <= 1;
                    bool isFlowered = ((tx * 7 + ty * 13) % 11) == 0 && !isFarmZone && !isPond;

                    Sprite chosen;
                    if (isPond) chosen = water;
                    else if (isShrineDeck) chosen = stone;
                    else if (isPath) chosen = path;
                    else if (isFarmhouseTile) chosen = path;
                    else if (isFarmZone) chosen = wheat;
                    else if (isFlowered) chosen = grass1Flowers;
                    else chosen = ((tx + ty) & 1) == 0 ? grass1 : grass2;

                    PlaceTile($"Tile_{tx}_{ty}", floorRoot, chosen, tx, ty);
                }
            }
        }

        private void PlaceTile(string name, Transform parent, Sprite sprite, int tx, int ty)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, worldPositionStays: false);
            go.transform.position = IsometricGrid.TileToWorld(tx, ty, z: 0f);

            SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            // Y-sort tiles among each other so front-row tiles' diamond tops
            // hide back-row tiles' side faces. Lower sortingOrder draws first.
            renderer.sortingOrder = -500 - (tx + ty);

            // Frost tint: tiles in the northern half (high ty) get a subtle
            // cool-blue-white shift to suggest a frost-bound mountain village.
            // Stonecradle is canon-cold (per docs/CONTENT/stonecradle.md).
            float frost = Mathf.Clamp01((ty + 7f) / 14f);
            float frostStrength = Mathf.SmoothStep(0f, 0.35f, frost - 0.4f);
            if (frostStrength > 0f)
            {
                Color c = Color.Lerp(Color.white, new Color(0.85f, 0.92f, 1.05f), frostStrength);
                renderer.color = c;
            }
        }

        // --- mountain backdrop ---

        private void BuildMountainBackdrop()
        {
            // Three procedural mountain silhouettes north of the playable area.
            // Sit far back via very negative sortingOrder so floor tiles draw
            // on top of their bases.
            Transform root = new GameObject("MountainBackdrop").transform;
            root.SetParent(transform, worldPositionStays: false);

            Color farthest = new Color(0.42f, 0.46f, 0.55f);
            Color far = new Color(0.32f, 0.36f, 0.45f);
            Color near = new Color(0.22f, 0.26f, 0.34f);

            // Mountains biased toward upper-left to frame the iso "north"
            // direction where the mine sits (world ~(-7, 3.5)).
            PlaceMountain(root, "Mtn-Far-Centre", new Vector3(-4f, 5.5f, 0), 16f, 6f, farthest, sortingOrder: -1000);
            PlaceMountain(root, "Mtn-Far-Left", new Vector3(-10f, 5f, 0), 11f, 5.2f, far, sortingOrder: -990);
            PlaceMountain(root, "Mtn-Far-Right", new Vector3(2f, 5.2f, 0), 12f, 5.5f, far, sortingOrder: -990);
            PlaceMountain(root, "Mtn-Near-MineBackdrop", new Vector3(-7f, 4.2f, 0), 9f, 3.8f, near, sortingOrder: -980);
            PlaceMountain(root, "Mtn-Near-Right", new Vector3(-1f, 3.8f, 0), 9f, 3.5f, near, sortingOrder: -980);

            // East range — backdrops the pond where Regin sits. Smaller and
            // closer than the northern peaks; gives the player a visual cue
            // that the east edge of the map is a wall, not a continuation.
            PlaceMountain(root, "Mtn-East-Far", new Vector3(15f, 4f, 0), 10f, 4.5f, far, sortingOrder: -990);
            PlaceMountain(root, "Mtn-East-Near", new Vector3(13.5f, 2.5f, 0), 7f, 3f, near, sortingOrder: -980);
        }

        private void PlaceMountain(Transform parent, string name, Vector3 worldPos, float widthUnits, float heightUnits, Color color, int sortingOrder)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, worldPositionStays: false);
            go.transform.position = worldPos;

            int w = Mathf.RoundToInt(widthUnits * 32f);
            int h = Mathf.RoundToInt(heightUnits * 32f);
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, mipChain: false);
            tex.filterMode = FilterMode.Point;
            tex.wrapMode = TextureWrapMode.Clamp;
            Color[] pixels = new Color[w * h];
            Color clear = new Color(0, 0, 0, 0);
            for (int y = 0; y < h; y++)
            {
                float ty = (float)y / Mathf.Max(1, h - 1);
                int halfFill = Mathf.RoundToInt((1f - ty) * (w / 2f));
                int leftEdge = (w / 2) - halfFill;
                int rightEdge = (w / 2) + halfFill;
                float jitter = (Mathf.PerlinNoise(y * 0.05f, 0f) - 0.5f) * 0.06f;
                Color rowColor = color + new Color(jitter, jitter, jitter, 0f);
                for (int x = 0; x < w; x++)
                {
                    pixels[y * w + x] = (x >= leftEdge && x <= rightEdge) ? rowColor : clear;
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();

            SpriteRenderer r = go.AddComponent<SpriteRenderer>();
            r.sprite = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0f), 32);
            r.sortingOrder = sortingOrder;
        }

        // --- farm (TASK-0024) ---

        private void BuildFarm()
        {
            // Farmhouse west of village. Farm zone wheat tiles already laid by
            // BuildIsometricFloor (iso tx -10..-7, ty -5..-2).
            PlaceBuilding("Farmhouse", MWHouses + "#1 little House 1", tx: -9, ty: -3);

            // Decorations around the farmhouse.
            PlaceProp("Farm-HayBale-1", MWObjects + "Hay bale", tx: -10, ty: -2);
            PlaceProp("Farm-HayBale-2", MWObjects + "Hay bale", tx: -10, ty: -5);
            PlaceProp("Farm-Stump", MWObjects + "Stump 2", tx: -7, ty: -5);

            // Fence pieces marking the farm perimeter (rough — sprites may
            // overlap or look stylistic; iterating with real fence tiling is
            // a future polish pass).
            PlaceProp("Farm-Fence-1", "Art/miniature-world/Fence", tx: -7, ty: -2);
            PlaceProp("Farm-Fence-2", "Art/miniature-world/Fence", tx: -7, ty: -3);
            PlaceProp("Farm-Fence-3", "Art/miniature-world/Fence(straight)", tx: -7, ty: -4);

            // A barrel by the farmhouse — feed for the animals (none yet).
            PlaceProp("Farm-Barrel", "Art/miniature-world/Outline/Decorations/Barrel", tx: -9, ty: -2);
        }

        // --- mine entrance ---

        private void BuildMineEntrance()
        {
            // The abandoned mine: hillside arch at the FAR NORTH (well outside
            // the village proper), at the base of the mountain backdrop.
            // Plot-load-bearing — the foreman vanished here.
            int tx = 0;
            int ty = 14;
            GameObject go = new GameObject("MineEntrance");
            go.transform.SetParent(transform, worldPositionStays: false);
            go.transform.position = IsometricGrid.TileToWorld(tx, ty, z: 0f);

            SpriteRenderer r = go.AddComponent<SpriteRenderer>();
            r.sprite = IsometricSpriteFactory.CreateHillsideArch(
                widthPx: 144,
                heightPx: 96,
                hillColor: new Color(0.42f, 0.40f, 0.42f),
                caveColor: new Color(0.05f, 0.05f, 0.06f),
                caveWidthPx: 36,
                caveHeightPx: 40);
            r.sortingOrder = Mathf.RoundToInt(-go.transform.position.y * 100f);

            go.AddComponent<MineEntrance>();
        }

        // --- shrine bell ---

        private void BuildShrineBell()
        {
            // The bell that rings in windless air (canon: docs/CONTENT/stonecradle.md).
            // Sits atop the shrine tower at iso (1, 1).
            Vector3 shrinePos = IsometricGrid.TileToWorld(1, 1, 0f);
            GameObject go = new GameObject("ShrineBell");
            go.transform.SetParent(transform, worldPositionStays: false);
            // Tower sprite is 48 px tall = 1.5 world units; place bell at top + small gap.
            go.transform.position = shrinePos + new Vector3(0f, 1.5f, 0f);

            SpriteRenderer r = go.AddComponent<SpriteRenderer>();
            r.sprite = IsometricSpriteFactory.CreateIsometricBlock(
                topColor: new Color(0.45f, 0.50f, 0.52f),
                leftFaceColor: new Color(0.55f, 0.62f, 0.65f),
                rightFaceColor: new Color(0.38f, 0.42f, 0.45f),
                blockHeightPx: 14);
            r.sortingOrder = Mathf.RoundToInt(-go.transform.position.y * 100f);
        }

        // --- decorations ---

        private void BuildDecorations()
        {
            // Inn area
            PlaceProp("Sign-Inn", "Art/miniature-world/Outline/Decorations/Hanging Sign", tx: -4, ty: -1);
            PlaceProp("Hay-Inn", MWObjects + "Hay bale", tx: -5, ty: -1);
            // Forge area
            PlaceProp("Barrel-Forge-1", "Art/miniature-world/Outline/Decorations/Barrel", tx: 5, ty: -2);
            PlaceProp("Barrel-Forge-2", "Art/miniature-world/Outline/Decorations/Mini barrel", tx: 5, ty: -3);
            // Shrine area
            PlaceProp("Sign-Shrine", "Art/miniature-world/Outline/Decorations/Sign 1", tx: 2, ty: 0);
            // Village centre well
            PlaceProp("Well", "Art/miniature-world/Outline/Decorations/Well", tx: -1, ty: 2);
            // Sign at southern entrance
            PlaceProp("Sign-Path", "Art/miniature-world/Outline/Decorations/Sign 2", tx: 0, ty: -6);
            // Boxes near forge
            PlaceProp("Box-Forge", "Art/miniature-world/Outline/Decorations/Box", tx: 6, ty: -2);
        }

        // --- buildings ---

        private void BuildBuildings()
        {
            // Stonecradle = dankey44 silhouettes recolored to stone walls +
            // slate roofs + wood accents. Per Harrison 2026-05-02: keep the
            // building shapes you liked, swap the warm-thatch palette to
            // stone & slate. BuildingRecolorer maps yellow→slate, light
            // walls→stone, brown→wood.

            BuildingRecolorer.Palette greyhearth = BuildingRecolorer.DefaultPalette();
            greyhearth.Stone = new Color(0.66f, 0.62f, 0.58f);   // warm hearth-light stone
            greyhearth.Slate = new Color(0.36f, 0.34f, 0.40f);
            GameObject inn = PlaceRecoloredBuilding("Inn", MWHouses + "#1 Wide House", tx: -4, ty: -2, palette: greyhearth);
            DoorTrigger innDoor = inn.AddComponent<DoorTrigger>();
            innDoor.Configure(buildingName: "the Greyhearth Inn", interiorSceneName: "Inn", interactRange: 1.4f);

            BuildingRecolorer.Palette shrinePal = BuildingRecolorer.DefaultPalette();
            shrinePal.Stone = new Color(0.74f, 0.72f, 0.70f);    // pale limestone
            shrinePal.Slate = new Color(0.26f, 0.30f, 0.40f);    // deep slate
            GameObject shrine = PlaceRecoloredBuilding("Shrine", MWHouses + "#1 Tower", tx: 1, ty: 1, palette: shrinePal);
            DoorTrigger shrineDoor = shrine.AddComponent<DoorTrigger>();
            shrineDoor.Configure(buildingName: "the Shrine", interiorSceneName: "Shrine", interactRange: 1.4f);

            BuildingRecolorer.Palette forgePal = BuildingRecolorer.DefaultPalette();
            forgePal.Stone = new Color(0.50f, 0.48f, 0.46f);     // soot-darkened
            forgePal.Slate = new Color(0.24f, 0.24f, 0.30f);     // very dark slate
            GameObject forge = PlaceRecoloredBuilding("Forge", MWHouses + "#1 Medium House", tx: 4, ty: -2, palette: forgePal);
            DoorTrigger forgeDoor = forge.AddComponent<DoorTrigger>();
            forgeDoor.Configure(buildingName: "Volundr's Forge", interiorSceneName: "Forge", interactRange: 1.4f);

            BuildingRecolorer.Palette bigHousePal = BuildingRecolorer.DefaultPalette();
            bigHousePal.Stone = new Color(0.62f, 0.58f, 0.56f);
            GameObject bigHouse = PlaceRecoloredBuilding("BigHouse", MWHouses + "#1 Big House", tx: -3, ty: 4, palette: bigHousePal);
            DoorTrigger bigHouseDoor = bigHouse.AddComponent<DoorTrigger>();
            bigHouseDoor.Configure(buildingName: "the Big House", interiorSceneName: "BigHouse", interactRange: 1.4f);

            BuildingRecolorer.Palette mercPal = BuildingRecolorer.DefaultPalette();
            mercPal.Stone = new Color(0.66f, 0.62f, 0.56f);      // sandier
            mercPal.Slate = new Color(0.34f, 0.32f, 0.36f);
            GameObject mercantile = PlaceRecoloredBuilding("Mercantile", MWHouses + "#1 Main Building", tx: 3, ty: 6, palette: mercPal);
            DoorTrigger mercDoor = mercantile.AddComponent<DoorTrigger>();
            mercDoor.Configure(buildingName: "Aldric's Mercantile", interiorSceneName: "Mercantile", interactRange: 1.4f);

            // Produce-stand: open wooden stall — kept as raw dankey44 sprite.
            PlaceBuilding("Market", MWHouses + "#U Market", tx: 4, ty: 6);
        }

        private GameObject PlaceRecoloredBuilding(string name, string resourcePath, int tx, int ty, BuildingRecolorer.Palette palette)
        {
            Sprite src = Resources.Load<Sprite>(resourcePath);
            GameObject go = new GameObject(name);
            go.transform.SetParent(transform, worldPositionStays: false);
            go.transform.position = IsometricGrid.TileToWorld(tx, ty, z: 0f);
            go.transform.localScale = Vector3.one * BuildingScale;

            SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
            if (src != null)
            {
                renderer.sprite = BuildingRecolorer.Recolor(src, palette);
            }
            else
            {
                Debug.LogWarning($"[SceneBootstrap] Building resource not found: {resourcePath}. Using procedural fallback block.");
                renderer.sprite = IsometricSpriteFactory.CreateIsometricBlock(palette.Stone, palette.Stone * 1.1f, palette.Stone * 0.85f, blockHeightPx: 48);
            }
            renderer.sortingOrder = Mathf.RoundToInt(-go.transform.position.y * 100f);
            return go;
        }

        private GameObject PlaceBuilding(string name, string resourcePath, int tx, int ty)
        {
            Sprite sprite = Resources.Load<Sprite>(resourcePath);
            GameObject go = new GameObject(name);
            go.transform.SetParent(transform, worldPositionStays: false);
            go.transform.position = IsometricGrid.TileToWorld(tx, ty, z: 0f);
            go.transform.localScale = Vector3.one * BuildingScale;

            SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
            if (sprite != null)
            {
                renderer.sprite = sprite;
            }
            else
            {
                Color fallback = new Color(0.30f, 0.25f, 0.22f);
                renderer.sprite = IsometricSpriteFactory.CreateIsometricBlock(fallback, fallback * 1.1f, fallback * 0.85f, blockHeightPx: 48);
                Debug.LogWarning($"[SceneBootstrap] Building resource not found: {resourcePath}. Using procedural fallback. (Filename has '#' — Resources.Load may need a renamed copy.)");
            }

            renderer.sortingOrder = Mathf.RoundToInt(-go.transform.position.y * 100f);
            return go;
        }

        // --- props ---

        private void BuildProps()
        {
            PlaceProp("Tree-N", MWObjects + "Tree(Pine)", tx: -5, ty: 5);
            PlaceProp("Tree-NE", MWObjects + "Tree 1", tx: 5, ty: 4);
            PlaceProp("Tree-NW", MWObjects + "Tree(Fir)", tx: -6, ty: 1);
            PlaceProp("Bush-Inn", MWObjects + "Bush 1(flowered)", tx: -3, ty: -1);
            PlaceProp("Bush-Forge", MWObjects + "Bush 2", tx: 5, ty: -1);
            PlaceProp("Rock-S", MWObjects + "Rock 2", tx: -5, ty: -5);
            PlaceProp("Stump", MWObjects + "Stump 1", tx: 6, ty: 5);
        }

        private void PlaceProp(string name, string resourcePath, int tx, int ty)
        {
            Sprite sprite = Resources.Load<Sprite>(resourcePath);
            if (sprite == null) return;
            GameObject go = new GameObject(name);
            go.transform.SetParent(transform, worldPositionStays: false);
            go.transform.position = IsometricGrid.TileToWorld(tx, ty, z: 0f);
            SpriteRenderer r = go.AddComponent<SpriteRenderer>();
            r.sprite = sprite;
            r.sortingOrder = Mathf.RoundToInt(-go.transform.position.y * 100f);
        }

        // --- characters ---

        private void BuildNPCs()
        {
            BuildNPC("npc.edda", "Edda the Innkeeper", tx: -3, ty: -3,
                tunic: new Color(0.55f, 0.20f, 0.18f),
                trousers: new Color(0.35f, 0.28f, 0.22f),
                cape: new Color(0.30f, 0.25f, 0.20f),
                helmet: new Color(0.85f, 0.72f, 0.45f),
                lines: new[]
                {
                    "You owe me three weeks of bed.",
                    "Walk it off. Up the hill. Captain Vela. Now.",
                    "And don't come back without a name.",
                });

            // Volundr (smith, formerly named "Halgrim" — renamed 2026-05-03 to
            // disambiguate from the deity Halgrim) lives inside the Forge
            // interior — see ForgeSceneBootstrap. The player must enter the
            // forge (door trigger on the Forge building) to trade with him.

            BuildNPC("npc.aoife", "Sister Aoife", tx: 0, ty: 0,
                tunic: new Color(0.45f, 0.45f, 0.55f),
                trousers: new Color(0.30f, 0.30f, 0.38f),
                cape: new Color(0.55f, 0.55f, 0.65f),
                helmet: new Color(0.95f, 0.92f, 0.88f),
                lines: new[]
                {
                    "Listen more than you speak today, child.",
                    "Halgrim turns his face when the bell rings on its own.",
                    "Whatever path you walk, walk it knowing.",
                }, role: VillagerRole.Priest);

            // Canonical Stonecradle NPCs from docs/CONTENT/stonecradle.md.

            BuildNPC("npc.tomas", "Tomas", tx: 4, ty: -4,
                tunic: new Color(0.45f, 0.30f, 0.20f),
                trousers: new Color(0.25f, 0.20f, 0.15f),
                cape: new Color(0.50f, 0.35f, 0.22f),
                helmet: new Color(0.30f, 0.22f, 0.15f),
                lines: new[]
                {
                    "Maela's not eating. You should go.",
                    "Her husband's been gone a week. The mine took him.",
                    "If you hear that bell again, don't pretend you didn't.",
                });

            BuildQuestNPC("npc.vela", "Captain Vela", tx: 0, ty: 12,
                tunic: new Color(0.20f, 0.30f, 0.45f),
                trousers: new Color(0.18f, 0.22f, 0.30f),
                cape: new Color(0.55f, 0.10f, 0.10f),
                helmet: new Color(0.65f, 0.65f, 0.70f),
                lines: new[]
                {
                    "Mine's closed. Foreman didn't come back.",
                    "If you're going in there, contract first. I don't pay for ghosts.",
                    "And bring back what you find. Whatever it is.",
                },
                offersQuestId: "",
                offersQuestTitle: "",
                altLines: new[]
                {
                    "Maela sent you. Right.",
                    "Take this contract. Hold it tight — it's the only thing the mine respects.",
                    "Mine's just up the path. Don't dawdle. Cold's getting in.",
                },
                altLinesAfterQuest: "quest.find-foreman",
                role: VillagerRole.Guard);

            // Regin — old miner, fishes the pond east of the village at the
            // foot of the east range (per Harrison 2026-05-03). Gateway from
            // chapter 1 (find body) into the valley-myths arc; talked to
            // AFTER the player has met Forsetmarr in Dalrheim. Norse-coded
            // name (Reginn from the Sigurd cycle) — fits WORLD_BIBLE.md
            // donating-culture rule.
            BuildNPC("npc.regin", "Regin", tx: 11, ty: 1,
                tunic: new Color(0.40f, 0.36f, 0.30f),
                trousers: new Color(0.25f, 0.22f, 0.18f),
                cape: new Color(0.50f, 0.45f, 0.38f),
                helmet: new Color(0.88f, 0.86f, 0.82f),
                lines: new[]
                {
                    "Hm. So Forsetmarr told you to come.",
                    "What you found in the dark — un-wounded, lantern still warm — those are old signs. My grandfather would have known them.",
                    "There are stories about this valley. Older than the Forge, older than the Bell. Things sleep down there. The tunnels were dug too deep, too long ago.",
                    "Sit. Cast a line. I'll tell you what I remember.",
                });

            BuildNPC("npc.bren", "Old Bren the Farmer", tx: -8, ty: -3,
                tunic: new Color(0.65f, 0.50f, 0.30f),
                trousers: new Color(0.30f, 0.25f, 0.18f),
                cape: new Color(0.50f, 0.42f, 0.30f),
                helmet: new Color(0.92f, 0.82f, 0.55f),
                lines: new[]
                {
                    "Wheat's coming in slow this year. Cold's not normal.",
                    "Heard about the foreman. Mine's no place for the living, even before that.",
                    "If you're heading north, take a hay-twist for the road. Burns warm.",
                }, role: VillagerRole.Farmer);

            BuildQuestNPC("npc.maela", "Maela", tx: -2, ty: 1,
                tunic: new Color(0.55f, 0.40f, 0.35f),
                trousers: new Color(0.30f, 0.25f, 0.22f),
                cape: new Color(0.65f, 0.55f, 0.50f),
                helmet: new Color(0.65f, 0.55f, 0.45f),
                lines: new[]
                {
                    "He went up to the mine. He didn't come down.",
                    "The bell rang the morning he left. Just once. No wind.",
                    "Find him. Or find what took him. Either is a kindness.",
                },
                offersQuestId: "quest.find-foreman",
                offersQuestTitle: "Find the Foreman",
                altLines: new[]
                {
                    "Bless you. Captain Vela can sign your contract.",
                    "And come back. Whatever you find, come back.",
                },
                altLinesAfterQuest: "quest.find-foreman");
        }

        private void BuildQuestNPC(string id, string displayName, int tx, int ty,
            Color tunic, Color trousers, Color cape, Color helmet, string[] lines,
            string offersQuestId, string offersQuestTitle, string[] altLines, string altLinesAfterQuest,
            VillagerRole role = VillagerRole.Generic)
        {
            GameObject root = new GameObject($"NPC-{id}");
            root.transform.SetParent(transform, worldPositionStays: false);
            root.transform.position = IsometricGrid.TileToWorld(tx, ty, z: 0f);

            GameObject spriteGo = new GameObject("Sprite");
            spriteGo.transform.SetParent(root.transform, worldPositionStays: false);
            spriteGo.transform.localScale = Vector3.one * CharacterScale;
            SpriteRenderer renderer = spriteGo.AddComponent<SpriteRenderer>();
            renderer.sprite = IsometricSpriteFactory.CreatePixelCharacter(
                VillagerOutfit.ForRole(role,
                    skin: new Color(0.92f, 0.78f, 0.62f),
                    tunic: tunic, trousers: trousers, cape: cape, accent: helmet));
            renderer.sortingOrder = Mathf.RoundToInt(-root.transform.position.y * 100f);

            NPC npc = root.AddComponent<NPC>();
            npc.ConfigureWithQuest(id, displayName, lines, offersQuestId, offersQuestTitle, altLines, altLinesAfterQuest);
        }

        private void BuildMerchantNPC(string id, string displayName, int tx, int ty,
            Color tunic, Color trousers, Color cape, Color helmet, MerchantNPC.Stock[] stock,
            VillagerRole role = VillagerRole.Merchant)
        {
            GameObject root = new GameObject($"NPC-{id}");
            root.transform.SetParent(transform, worldPositionStays: false);
            root.transform.position = IsometricGrid.TileToWorld(tx, ty, z: 0f);

            GameObject spriteGo = new GameObject("Sprite");
            spriteGo.transform.SetParent(root.transform, worldPositionStays: false);
            spriteGo.transform.localScale = Vector3.one * CharacterScale;
            SpriteRenderer renderer = spriteGo.AddComponent<SpriteRenderer>();
            renderer.sprite = IsometricSpriteFactory.CreatePixelCharacter(
                VillagerOutfit.ForRole(role,
                    skin: new Color(0.92f, 0.78f, 0.62f),
                    tunic: tunic, trousers: trousers, cape: cape, accent: helmet));
            renderer.sortingOrder = Mathf.RoundToInt(-root.transform.position.y * 100f);

            MerchantNPC merchant = root.AddComponent<MerchantNPC>();
            merchant.ConfigureMerchant(id, displayName, stock,
                new[] { "(merchant — talk opens trade)" });
        }

        private void BuildNPC(string id, string displayName, int tx, int ty,
            Color tunic, Color trousers, Color cape, Color helmet, string[] lines,
            VillagerRole role = VillagerRole.Generic)
        {
            GameObject root = new GameObject($"NPC-{id}");
            root.transform.SetParent(transform, worldPositionStays: false);
            root.transform.position = IsometricGrid.TileToWorld(tx, ty, z: 0f);

            GameObject spriteGo = new GameObject("Sprite");
            spriteGo.transform.SetParent(root.transform, worldPositionStays: false);
            spriteGo.transform.localScale = Vector3.one * CharacterScale;
            SpriteRenderer renderer = spriteGo.AddComponent<SpriteRenderer>();
            renderer.sprite = IsometricSpriteFactory.CreatePixelCharacter(
                VillagerOutfit.ForRole(role,
                    skin: new Color(0.92f, 0.78f, 0.62f),
                    tunic: tunic, trousers: trousers, cape: cape, accent: helmet));
            renderer.sortingOrder = Mathf.RoundToInt(-root.transform.position.y * 100f);

            NPC npc = root.AddComponent<NPC>();
            npc.Configure(id, displayName, lines);
        }

        private GameObject BuildPlayer()
        {
            GameObject root = new GameObject("Player");
            root.transform.SetParent(transform, worldPositionStays: false);
            root.transform.position = IsometricGrid.TileToWorld(0, -2, z: 0f);

            GameObject spriteGo = new GameObject("Sprite");
            spriteGo.transform.SetParent(root.transform, worldPositionStays: false);
            spriteGo.transform.localScale = Vector3.one * CharacterScale;
            SpriteRenderer renderer = spriteGo.AddComponent<SpriteRenderer>();
            renderer.sprite = IsometricSpriteFactory.CreatePixelCharacter(
                skin: new Color(0.92f, 0.78f, 0.62f),
                tunic: new Color(0.62f, 0.20f, 0.18f),
                trousers: new Color(0.30f, 0.22f, 0.18f),
                cape: new Color(0.78f, 0.18f, 0.18f),
                helmet: new Color(0.75f, 0.75f, 0.78f));

            PlayerController controller = root.AddComponent<PlayerController>();
            PixelCharacterBob bob = root.AddComponent<PixelCharacterBob>();
            bob.Wire(controller, spriteGo.transform);
            root.AddComponent<PlayerInteraction>();

            YSort sort = root.AddComponent<YSort>();
            sort.Wire(renderer);

            return root;
        }

        private void BuildDialoguePanel()
        {
            GameObject panel = new GameObject("DialoguePanel");
            panel.AddComponent<DialoguePanel>();
            // Trading panel singleton lives in the village too so any
            // outdoor merchant (e.g., the smith via TASK-0023) can open it
            // without needing a building entry.
            GameObject trade = new GameObject("TradingPanel");
            trade.AddComponent<TradingPanel>();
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
            cam.orthographicSize = 4f;

            CameraFollow2D follow = cam.GetComponent<CameraFollow2D>();
            if (follow == null) follow = cam.gameObject.AddComponent<CameraFollow2D>();
            follow.SetTarget(target);

            PixelCameraSetup.Apply(cam, assetsPPU: 32, refResolutionX: 480, refResolutionY: 270);
        }

        private void ApplyLightsAndFlicker()
        {
            SceneLights lights = gameObject.AddComponent<SceneLights>();
            lights.TryApply();

            AttachFlicker(lights, "InnLantern", baseIntensity: 0.7f, amplitude: 0.10f, speed: 1.4f);
            AttachFlicker(lights, "ForgeGlow", baseIntensity: 0.7f, amplitude: 0.12f, speed: 2.1f);
            AttachFlicker(lights, "ShrineGlint", baseIntensity: 0.35f, amplitude: 0.05f, speed: 0.7f);
        }

        private void AttachFlicker(SceneLights lights, string lightName, float baseIntensity, float amplitude, float speed)
        {
            if (!lights.CreatedLights.TryGetValue(lightName, out GameObject lightGo)) return;
            LightFlicker flicker = lightGo.AddComponent<LightFlicker>();
            flicker.Configure(baseIntensity, amplitude, speed);
        }

        private void RestorePlayerPositionFromSave()
        {
            GameState state = SaveRepository.Instance.Load();
            // If we're returning from an interior, drop the player at where
            // they were standing in the village. Otherwise use the persisted
            // PlayerPosition (last quit).
            Vector2 target = state.LastVillagePosition != Vector2.zero
                ? state.LastVillagePosition
                : state.PlayerPosition;

            if (target != Vector2.zero)
            {
                _player.transform.position = new Vector3(target.x, target.y, 0f);
            }
        }

        private void SavePlayerPosition()
        {
            if (_player == null) return;
            GameState state = SaveRepository.Instance.Load();
            Vector2 pos = new Vector2(_player.transform.position.x, _player.transform.position.y);
            state.PlayerPosition = pos;
            state.LastVillagePosition = pos; // village is the player's "home base"
            SaveRepository.Instance.Save(state);
        }

        private Sprite LoadOrFallbackTile(string resourcePath, Color fallbackColor)
        {
            Sprite s = Resources.Load<Sprite>(resourcePath);
            if (s != null) return s;
            Debug.LogWarning($"[SceneBootstrap] Tile resource not found: {resourcePath}. Using procedural fallback.");
            return IsometricSpriteFactory.CreateDiamondTile(fallbackColor);
        }
    }
}
