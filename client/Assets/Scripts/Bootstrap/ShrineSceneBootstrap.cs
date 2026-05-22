using UnityEngine;
using Aetheria.World;
using Aetheria.UI;

namespace Aetheria.Bootstrap
{
    /// <summary>
    /// Interior of the Stonecradle shrine. Flagstone floor, a plain stone altar
    /// flanked by candle-stands, worshipper benches, and Sister Aoife. Mirrors
    /// the Inn/Forge interior pattern (no merchant / no trading panel).
    ///
    /// §23: the altar is deliberately DEITY-NEUTRAL — a bare stone slab + candles,
    /// no carved god-image, no holy symbol, no inscription. The pantheon is an
    /// open question (ADR-0008 / TASK-0010); a later ADR can replace the slab with
    /// a real shrine-image without retconning anything. Aoife's lines are reused
    /// verbatim from the village (already-shipped canon).
    /// </summary>
    public class ShrineSceneBootstrap : MonoBehaviour
    {
        private GameObject _player;

        private void Awake()
        {
            BuildInteriorFloor();
            BuildAltar();
            BuildBenches();
            BuildAoife();
            BuildExitDoor();
            _player = BuildPlayer();
            BuildDialoguePanel();
            ConfigureMainCamera(_player.transform);
        }

        private void BuildInteriorFloor()
        {
            Sprite flagA = IsometricSpriteFactory.CreateFlagstoneTile(new Color(0.70f, 0.68f, 0.66f), new Color(0.32f, 0.30f, 0.28f));
            Sprite flagB = IsometricSpriteFactory.CreateFlagstoneTile(new Color(0.62f, 0.60f, 0.59f), new Color(0.28f, 0.26f, 0.25f));

            Transform floorRoot = new GameObject("Floor").transform;
            floorRoot.SetParent(transform, worldPositionStays: false);

            for (int tx = -4; tx <= 4; tx++)
            {
                for (int ty = -4; ty <= 4; ty++)
                {
                    Sprite chosen = ((tx + ty) & 1) == 0 ? flagA : flagB;
                    GameObject t = new GameObject($"Tile_{tx}_{ty}");
                    t.transform.SetParent(floorRoot, worldPositionStays: false);
                    t.transform.position = IsometricGrid.TileToWorld(tx, ty, z: 0f);
                    SpriteRenderer r = t.AddComponent<SpriteRenderer>();
                    r.sprite = chosen;
                    r.sortingOrder = -500 - (tx + ty);
                }
            }
        }

        private void BuildAltar()
        {
            // Plain pale-stone slab — no figure, no symbol, no inscription.
            Sprite slab = IsometricSpriteFactory.CreateIsometricBlock(
                new Color(0.78f, 0.76f, 0.72f), new Color(0.62f, 0.60f, 0.57f), new Color(0.50f, 0.48f, 0.46f), blockHeightPx: 24);
            PlaceProp("Altar", 0, 2, slab);

            // Two candle-stands flanking it (dark iron post + warm flame block).
            Sprite stand = IsometricSpriteFactory.CreateIsometricBlock(
                new Color(0.16f, 0.15f, 0.14f), new Color(0.22f, 0.20f, 0.18f), new Color(0.12f, 0.11f, 0.10f), blockHeightPx: 20);
            Sprite flame = IsometricSpriteFactory.CreateIsometricBlock(
                new Color(0.98f, 0.78f, 0.32f), new Color(0.95f, 0.62f, 0.20f), new Color(0.85f, 0.50f, 0.15f), blockHeightPx: 6);
            PlaceProp("CandleStand_L", -1, 2, stand);
            PlaceProp("Flame_L", -1, 2, flame, yWorldNudge: 0.65f);
            PlaceProp("CandleStand_R", 1, 2, stand);
            PlaceProp("Flame_R", 1, 2, flame, yWorldNudge: 0.65f);
        }

        private void BuildBenches()
        {
            Sprite bench = IsometricSpriteFactory.CreateIsometricBlock(
                new Color(0.45f, 0.32f, 0.20f), new Color(0.50f, 0.36f, 0.22f), new Color(0.34f, 0.24f, 0.15f), blockHeightPx: 10);
            PlaceProp("Bench_L", -2, -1, bench);
            PlaceProp("Bench_R", 2, -1, bench);
        }

        private void BuildAoife()
        {
            GameObject root = new GameObject("NPC-aoife-inside");
            root.transform.SetParent(transform, worldPositionStays: false);
            root.transform.position = IsometricGrid.TileToWorld(0, 1, z: 0f);

            GameObject spriteGo = new GameObject("Sprite");
            spriteGo.transform.SetParent(root.transform, worldPositionStays: false);
            spriteGo.transform.localScale = Vector3.one * 0.6f;
            SpriteRenderer renderer = spriteGo.AddComponent<SpriteRenderer>();
            renderer.sprite = IsometricSpriteFactory.CreatePixelCharacter(
                VillagerOutfit.ForRole(VillagerRole.Priest,
                    skin: new Color(0.92f, 0.78f, 0.62f),
                    tunic: new Color(0.45f, 0.45f, 0.55f),
                    trousers: new Color(0.30f, 0.30f, 0.38f),
                    cape: new Color(0.55f, 0.55f, 0.65f),
                    accent: new Color(0.95f, 0.92f, 0.88f)));
            renderer.sortingOrder = Mathf.RoundToInt(-root.transform.position.y * 100f);

            NPC npc = root.AddComponent<NPC>();
            npc.Configure("npc.aoife.inside", "Sister Aoife",
                new[]
                {
                    "Listen more than you speak today, child.",
                    "Halgrim turns his face when the bell rings on its own.",
                    "Whatever path you walk, walk it knowing.",
                });
        }

        private GameObject PlaceProp(string name, int tx, int ty, Sprite sprite, float yWorldNudge = 0f)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(transform, worldPositionStays: false);
            go.transform.position = IsometricGrid.TileToWorld(tx, ty, z: 0f) + new Vector3(0f, yWorldNudge, 0f);
            SpriteRenderer r = go.AddComponent<SpriteRenderer>();
            r.sprite = sprite;
            r.sortingOrder = Mathf.RoundToInt(-IsometricGrid.TileToWorld(tx, ty, z: 0f).y * 100f) + (yWorldNudge > 0f ? 1 : 0);
            return go;
        }

        private void BuildExitDoor()
        {
            GameObject door = new GameObject("ExitDoor");
            door.transform.SetParent(transform, worldPositionStays: false);
            door.transform.position = IsometricGrid.TileToWorld(0, -4, z: 0f);
            door.AddComponent<ExitDoorTrigger>();

            GameObject mark = new GameObject("DoorMark");
            mark.transform.SetParent(door.transform, worldPositionStays: false);
            SpriteRenderer r = mark.AddComponent<SpriteRenderer>();
            r.sprite = IsometricSpriteFactory.CreateIsometricBlock(
                topColor: new Color(0.30f, 0.20f, 0.15f),
                leftFaceColor: new Color(0.55f, 0.40f, 0.25f),
                rightFaceColor: new Color(0.40f, 0.28f, 0.20f),
                blockHeightPx: 32);
            r.sortingOrder = Mathf.RoundToInt(-door.transform.position.y * 100f);
        }

        private GameObject BuildPlayer()
        {
            GameObject root = new GameObject("Player");
            root.transform.SetParent(transform, worldPositionStays: false);
            root.transform.position = IsometricGrid.TileToWorld(0, -3, z: 0f);

            GameObject spriteGo = new GameObject("Sprite");
            spriteGo.transform.SetParent(root.transform, worldPositionStays: false);
            spriteGo.transform.localScale = Vector3.one * 0.6f;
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
            cam.orthographicSize = 3f;
            cam.backgroundColor = new Color(0.06f, 0.06f, 0.09f); // cool candle-lit dark

            CameraFollow2D follow = cam.GetComponent<CameraFollow2D>();
            if (follow == null) follow = cam.gameObject.AddComponent<CameraFollow2D>();
            follow.SetTarget(target);

            PixelCameraSetup.Apply(cam, assetsPPU: 32, refResolutionX: 480, refResolutionY: 270);
        }
    }
}
