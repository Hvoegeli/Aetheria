using UnityEngine;
using Aetheria.World;
using Aetheria.UI;
using Aetheria.Save;

namespace Aetheria.Bootstrap
{
    /// <summary>
    /// Interior of the Greyhearth Inn. Procedurally builds a small wooden-floor
    /// common room with a placeholder bar NPC and an exit door. Smoke-test only
    /// — replace with proper interior assets when art lands.
    /// </summary>
    public class InnSceneBootstrap : MonoBehaviour
    {
        private GameObject _player;

        private const string MWTiles = "Art/miniature-world/Tiles/";

        private void Awake()
        {
            BuildInteriorFloor();
            BuildBarstoolNPC();
            BuildExitDoor();
            _player = BuildPlayer();
            BuildDialoguePanel();
            ConfigureMainCamera(_player.transform);
        }

        // --- floor ---

        private void BuildInteriorFloor()
        {
            // Use Dirt Block tiles as wooden-plank-ish floor; fall back to
            // procedural diamond if missing.
            Sprite plank = Resources.Load<Sprite>(MWTiles + "Dirt Block 1");
            if (plank == null) plank = IsometricSpriteFactory.CreateDiamondTile(new Color(0.40f, 0.28f, 0.18f));

            Sprite plankAlt = Resources.Load<Sprite>(MWTiles + "Dirt Block 2");
            if (plankAlt == null) plankAlt = IsometricSpriteFactory.CreateDiamondTile(new Color(0.36f, 0.24f, 0.16f));

            Transform floorRoot = new GameObject("Floor").transform;
            floorRoot.SetParent(transform, worldPositionStays: false);

            for (int tx = -4; tx <= 4; tx++)
            {
                for (int ty = -4; ty <= 4; ty++)
                {
                    Sprite chosen = ((tx + ty) & 1) == 0 ? plank : plankAlt;
                    GameObject t = new GameObject($"Tile_{tx}_{ty}");
                    t.transform.SetParent(floorRoot, worldPositionStays: false);
                    t.transform.position = IsometricGrid.TileToWorld(tx, ty, z: 0f);
                    SpriteRenderer r = t.AddComponent<SpriteRenderer>();
                    r.sprite = chosen;
                    r.sortingOrder = -500 - (tx + ty);
                }
            }
        }

        // --- NPCs ---

        private void BuildBarstoolNPC()
        {
            // Edda again — same character as outside, behind the bar inside.
            // Until proper inside-vs-outside NPC handling, this is a fresh
            // placeholder NPC for the smoke test.
            int tx = 0;
            int ty = 2;
            GameObject root = new GameObject("NPC-edda-inside");
            root.transform.SetParent(transform, worldPositionStays: false);
            root.transform.position = IsometricGrid.TileToWorld(tx, ty, z: 0f);

            GameObject spriteGo = new GameObject("Sprite");
            spriteGo.transform.SetParent(root.transform, worldPositionStays: false);
            spriteGo.transform.localScale = Vector3.one * 0.6f;
            SpriteRenderer renderer = spriteGo.AddComponent<SpriteRenderer>();
            renderer.sprite = IsometricSpriteFactory.CreatePixelCharacter(
                VillagerOutfit.ForRole(VillagerRole.Innkeeper,
                    skin: new Color(0.92f, 0.78f, 0.62f),
                    tunic: new Color(0.55f, 0.20f, 0.18f),
                    trousers: new Color(0.35f, 0.28f, 0.22f),
                    cape: new Color(0.30f, 0.25f, 0.20f),
                    accent: new Color(0.85f, 0.72f, 0.45f)));
            renderer.sortingOrder = Mathf.RoundToInt(-root.transform.position.y * 100f);

            NPC npc = root.AddComponent<NPC>();
            npc.Configure("npc.edda.inside", "Edda the Innkeeper",
                new[]
                {
                    "Inside, finally. Sit if you like; drink if you can pay.",
                    "Maela's been by twice already today. She's not eating again.",
                    "Walls keep the wind out. The bell rings anyway.",
                });
        }

        // --- exit door ---

        private void BuildExitDoor()
        {
            GameObject door = new GameObject("ExitDoor");
            door.transform.SetParent(transform, worldPositionStays: false);
            door.transform.position = IsometricGrid.TileToWorld(0, -4, z: 0f);
            door.AddComponent<ExitDoorTrigger>();

            // Visual placeholder: a small dark sprite to mark the door.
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

        // --- player ---

        private GameObject BuildPlayer()
        {
            GameObject root = new GameObject("Player");
            root.transform.SetParent(transform, worldPositionStays: false);
            // Drop player just inside the door.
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
            cam.backgroundColor = new Color(0.05f, 0.04f, 0.04f); // dark interior

            CameraFollow2D follow = cam.GetComponent<CameraFollow2D>();
            if (follow == null) follow = cam.gameObject.AddComponent<CameraFollow2D>();
            follow.SetTarget(target);

            PixelCameraSetup.Apply(cam, assetsPPU: 32, refResolutionX: 480, refResolutionY: 270);
        }
    }
}
