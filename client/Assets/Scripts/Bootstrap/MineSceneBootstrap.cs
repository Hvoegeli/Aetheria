using UnityEngine;
using Aetheria.World;
using Aetheria.UI;
using Aetheria.Quest;

namespace Aetheria.Bootstrap
{
    /// <summary>
    /// Interior of the abandoned mine. Two rooms joined by a cart-track tunnel,
    /// plus a lootable side-chamber. Room 1 (entrance) holds the foreman's
    /// satchel (clue); Room 2 (back chamber) holds his body before an
    /// unremarkable wall, which yields the bauble. Built procedurally, mirroring
    /// the Inn/Forge interior pattern.
    ///
    /// §23: the wall behind the body is deliberately plain — nothing is named
    /// or canonized about what lies beyond it.
    /// </summary>
    public class MineSceneBootstrap : MonoBehaviour
    {
        private GameObject _player;

        private void Awake()
        {
            BuildFloor();
            BuildCartTracks();
            BuildWalls();
            BuildProps();
            BuildSatchel();
            BuildForemanBody();
            BuildChest();
            BuildExitDoor();
            _player = BuildPlayer();
            BuildDialoguePanel();
            ConfigureMainCamera(_player.transform);

            // TASK-0042 convention: announce the zone once on scene start.
            QuestEngine.Notify("enter-zone", "zone.mine");
        }

        // --- floor / rooms ---

        private void BuildFloor()
        {
            Sprite stoneA = IsometricSpriteFactory.CreateCobbleTile(new Color(0.34f, 0.32f, 0.34f), new Color(0.20f, 0.19f, 0.21f));
            Sprite stoneB = IsometricSpriteFactory.CreateCobbleTile(new Color(0.30f, 0.28f, 0.31f), new Color(0.18f, 0.17f, 0.19f));

            Transform floorRoot = new GameObject("Floor").transform;
            floorRoot.SetParent(transform, worldPositionStays: false);

            PlaceFloorRect(floorRoot, stoneA, stoneB, -3, 3, -4, 1);  // Room 1 (entrance)
            PlaceFloorRect(floorRoot, stoneA, stoneB, -1, 1, 2, 5);   // Tunnel
            PlaceFloorRect(floorRoot, stoneA, stoneB, -5, 5, 6, 11);  // Room 2 (back chamber)
            PlaceFloorRect(floorRoot, stoneA, stoneB, 4, 8, -2, 2);   // Side chamber
        }

        private void PlaceFloorRect(Transform root, Sprite a, Sprite b, int x0, int x1, int y0, int y1)
        {
            for (int tx = x0; tx <= x1; tx++)
            {
                for (int ty = y0; ty <= y1; ty++)
                {
                    Sprite chosen = ((tx + ty) & 1) == 0 ? a : b;
                    GameObject t = new GameObject($"Tile_{tx}_{ty}");
                    t.transform.SetParent(root, worldPositionStays: false);
                    t.transform.position = IsometricGrid.TileToWorld(tx, ty, z: 0f);
                    SpriteRenderer r = t.AddComponent<SpriteRenderer>();
                    r.sprite = chosen;
                    r.sortingOrder = -500 - (tx + ty);
                }
            }
        }

        private void BuildCartTracks()
        {
            Sprite track = IsometricSpriteFactory.CreateDiamondTile(new Color(0.16f, 0.14f, 0.14f));
            Transform root = new GameObject("CartTracks").transform;
            root.SetParent(transform, worldPositionStays: false);
            for (int ty = -3; ty <= 10; ty++)
            {
                GameObject t = new GameObject($"Track_{ty}");
                t.transform.SetParent(root, worldPositionStays: false);
                t.transform.position = IsometricGrid.TileToWorld(0, ty, z: 0f);
                SpriteRenderer r = t.AddComponent<SpriteRenderer>();
                r.sprite = track;
                r.sortingOrder = -499 - ty; // just above the floor tile
            }
        }

        private void BuildWalls()
        {
            // The unremarkable back wall behind the foreman, plus a few edge rocks.
            Sprite wall = IsometricSpriteFactory.CreateIsometricBlock(
                new Color(0.22f, 0.20f, 0.22f), new Color(0.30f, 0.28f, 0.30f), new Color(0.16f, 0.15f, 0.17f), blockHeightPx: 48);
            for (int tx = -5; tx <= 5; tx++) PlaceBlock($"BackWall_{tx}", tx, 12, wall);

            Sprite rock = IsometricSpriteFactory.CreateIsometricBlock(
                new Color(0.26f, 0.24f, 0.25f), new Color(0.32f, 0.30f, 0.31f), new Color(0.18f, 0.17f, 0.18f), blockHeightPx: 28);
            PlaceBlock("Rock_A", -5, 7, rock);
            PlaceBlock("Rock_B", 5, 8, rock);
            PlaceBlock("Rock_C", -3, 0, rock, 0.8f);
            PlaceBlock("Rock_D", 8, 1, rock, 0.9f);
        }

        // --- props ---

        private void BuildProps()
        {
            Sprite crate = IsometricSpriteFactory.CreateIsometricBlock(
                new Color(0.45f, 0.32f, 0.18f), new Color(0.50f, 0.36f, 0.20f), new Color(0.35f, 0.25f, 0.15f), blockHeightPx: 22);
            PlaceBlock("Crate_A", -2, -2, crate);
            PlaceBlock("Crate_B", 2, 1, crate, 0.9f);

            Sprite cart = IsometricSpriteFactory.CreateIsometricBlock(
                new Color(0.26f, 0.23f, 0.21f), new Color(0.33f, 0.29f, 0.26f), new Color(0.18f, 0.16f, 0.15f), blockHeightPx: 18);
            PlaceBlock("Cart_A", -2, 0, cart);
            PlaceBlock("Cart_B", 1, 4, cart);

            Sprite scaffold = IsometricSpriteFactory.CreateIsometricBlock(
                new Color(0.42f, 0.30f, 0.18f), new Color(0.48f, 0.34f, 0.20f), new Color(0.30f, 0.22f, 0.14f), blockHeightPx: 56);
            PlaceBlock("Scaffold_A", -4, 8, scaffold);
            PlaceBlock("Scaffold_B", 4, 9, scaffold);
        }

        private void BuildSatchel()
        {
            Sprite satchel = IsometricSpriteFactory.CreateIsometricBlock(
                new Color(0.40f, 0.28f, 0.16f), new Color(0.48f, 0.34f, 0.20f), new Color(0.30f, 0.20f, 0.12f), blockHeightPx: 10);
            GameObject go = PlaceBlock("Satchel", 2, -1, satchel, 0.7f);
            MineInteractable mi = go.AddComponent<MineInteractable>();
            mi.Configure(
                promptText: "[E] Examine the satchel",
                playerLine: "The foreman was here. I should check deeper into the mine.",
                notifyKind: "pickup",
                notifyId: "quest.foremans-satchel");
        }

        private void BuildForemanBody()
        {
            GameObject root = new GameObject("ForemanBody");
            root.transform.SetParent(transform, worldPositionStays: false);
            root.transform.position = IsometricGrid.TileToWorld(0, 10, z: 0f);

            GameObject spriteGo = new GameObject("Sprite");
            spriteGo.transform.SetParent(root.transform, worldPositionStays: false);
            spriteGo.transform.localScale = Vector3.one * 0.6f;
            spriteGo.transform.localRotation = Quaternion.Euler(0f, 0f, -80f); // lying prone
            SpriteRenderer r = spriteGo.AddComponent<SpriteRenderer>();
            r.sprite = IsometricSpriteFactory.CreatePixelCharacter(
                skin: new Color(0.70f, 0.66f, 0.62f),
                tunic: new Color(0.40f, 0.38f, 0.36f),
                trousers: new Color(0.30f, 0.28f, 0.26f),
                cape: new Color(0.35f, 0.30f, 0.28f),
                helmet: new Color(0.45f, 0.42f, 0.40f));
            r.sortingOrder = Mathf.RoundToInt(-root.transform.position.y * 100f);

            MineInteractable mi = root.AddComponent<MineInteractable>();
            mi.Configure(
                promptText: "[E] Examine the foreman",
                playerLine: "There doesn't appear to be anything wrong with the foreman. I wonder what happened.... What's this?",
                notifyKind: "pickup",
                notifyId: "quest.foremans-bauble",
                depositItemId: "quest.foremans-bauble",
                baubleFlourish: true);
        }

        private void BuildChest()
        {
            Sprite chest = IsometricSpriteFactory.CreateIsometricBlock(
                new Color(0.42f, 0.30f, 0.16f), new Color(0.50f, 0.36f, 0.18f), new Color(0.32f, 0.22f, 0.12f), blockHeightPx: 16);
            GameObject go = PlaceBlock("Chest", 7, 0, chest, 0.8f);
            go.AddComponent<MineChest>();
        }

        private GameObject PlaceBlock(string name, int tx, int ty, Sprite sprite, float scale = 1f)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(transform, worldPositionStays: false);
            go.transform.position = IsometricGrid.TileToWorld(tx, ty, z: 0f);
            go.transform.localScale = Vector3.one * scale;
            SpriteRenderer r = go.AddComponent<SpriteRenderer>();
            r.sprite = sprite;
            r.sortingOrder = Mathf.RoundToInt(-go.transform.position.y * 100f);
            return go;
        }

        // --- exit door / player / panels / camera (mirrors ForgeSceneBootstrap) ---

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
                topColor: new Color(0.20f, 0.16f, 0.14f),
                leftFaceColor: new Color(0.40f, 0.30f, 0.20f),
                rightFaceColor: new Color(0.28f, 0.20f, 0.14f),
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
            cam.backgroundColor = new Color(0.04f, 0.04f, 0.06f); // deep underground dark

            CameraFollow2D follow = cam.GetComponent<CameraFollow2D>();
            if (follow == null) follow = cam.gameObject.AddComponent<CameraFollow2D>();
            follow.SetTarget(target);

            PixelCameraSetup.Apply(cam, assetsPPU: 32, refResolutionX: 480, refResolutionY: 270);
        }
    }
}
