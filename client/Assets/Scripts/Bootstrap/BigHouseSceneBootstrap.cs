using UnityEngine;
using Aetheria.World;
using Aetheria.UI;

namespace Aetheria.Bootstrap
{
    /// <summary>
    /// Interior of the Big House — a modest notable's home: warm plank floor,
    /// a hearth, a table with benches. Mirrors the Inn interior pattern.
    ///
    /// §23 / canon: intentionally UNPOPULATED. No canonical resident is assigned
    /// to the Big House in the world bible, and inventing a named occupant would
    /// be a §23 act. The furnished-but-empty room reads as "someone important
    /// lives here, not yet introduced" — honest and reversible.
    /// </summary>
    public class BigHouseSceneBootstrap : MonoBehaviour
    {
        private GameObject _player;

        private void Awake()
        {
            BuildInteriorFloor();
            BuildHearth();
            BuildFurnishings();
            BuildExitDoor();
            _player = BuildPlayer();
            BuildDialoguePanel();
            ConfigureMainCamera(_player.transform);
        }

        private void BuildInteriorFloor()
        {
            Sprite plankA = IsometricSpriteFactory.CreateDiamondTile(new Color(0.42f, 0.30f, 0.20f));
            Sprite plankB = IsometricSpriteFactory.CreateDiamondTile(new Color(0.36f, 0.26f, 0.17f));

            Transform floorRoot = new GameObject("Floor").transform;
            floorRoot.SetParent(transform, worldPositionStays: false);

            for (int tx = -4; tx <= 4; tx++)
            {
                for (int ty = -4; ty <= 4; ty++)
                {
                    Sprite chosen = ((tx + ty) & 1) == 0 ? plankA : plankB;
                    GameObject t = new GameObject($"Tile_{tx}_{ty}");
                    t.transform.SetParent(floorRoot, worldPositionStays: false);
                    t.transform.position = IsometricGrid.TileToWorld(tx, ty, z: 0f);
                    SpriteRenderer r = t.AddComponent<SpriteRenderer>();
                    r.sprite = chosen;
                    r.sortingOrder = -500 - (tx + ty);
                }
            }
        }

        private void BuildHearth()
        {
            Sprite stone = IsometricSpriteFactory.CreateIsometricBlock(
                new Color(0.45f, 0.42f, 0.40f), new Color(0.55f, 0.50f, 0.46f), new Color(0.36f, 0.33f, 0.31f), blockHeightPx: 36);
            PlaceProp("Hearth", 0, 3, stone);

            Sprite fire = IsometricSpriteFactory.CreateIsometricBlock(
                new Color(0.98f, 0.70f, 0.30f), new Color(0.92f, 0.52f, 0.18f), new Color(0.82f, 0.42f, 0.14f), blockHeightPx: 10);
            PlaceProp("HearthFire", 0, 3, fire, yWorldNudge: 0.35f);
        }

        private void BuildFurnishings()
        {
            Sprite table = IsometricSpriteFactory.CreateIsometricBlock(
                new Color(0.45f, 0.32f, 0.20f), new Color(0.50f, 0.36f, 0.22f), new Color(0.34f, 0.24f, 0.15f), blockHeightPx: 16);
            PlaceProp("Table", 0, 0, table, scale: 1.2f);

            Sprite bench = IsometricSpriteFactory.CreateIsometricBlock(
                new Color(0.42f, 0.30f, 0.19f), new Color(0.48f, 0.34f, 0.21f), new Color(0.32f, 0.22f, 0.14f), blockHeightPx: 9);
            PlaceProp("Bench_L", -1, 0, bench);
            PlaceProp("Bench_R", 1, 0, bench);

            // A couple of existing decoration sprites if available; procedural fallback.
            PlaceDecoOrBlock("Barrel", "Art/miniature-world/Outline/Decorations/Barrel", -3, 2);
            PlaceDecoOrBlock("Box", "Art/miniature-world/Outline/Decorations/Box", 3, 2);
        }

        private void PlaceDecoOrBlock(string name, string resourcePath, int tx, int ty)
        {
            Sprite sprite = Resources.Load<Sprite>(resourcePath);
            if (sprite == null)
                sprite = IsometricSpriteFactory.CreateIsometricBlock(
                    new Color(0.45f, 0.32f, 0.18f), new Color(0.50f, 0.36f, 0.20f), new Color(0.35f, 0.25f, 0.15f), blockHeightPx: 18);
            PlaceProp(name, tx, ty, sprite);
        }

        private GameObject PlaceProp(string name, int tx, int ty, Sprite sprite, float scale = 1f, float yWorldNudge = 0f)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(transform, worldPositionStays: false);
            go.transform.position = IsometricGrid.TileToWorld(tx, ty, z: 0f) + new Vector3(0f, yWorldNudge, 0f);
            go.transform.localScale = Vector3.one * scale;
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
            cam.backgroundColor = new Color(0.07f, 0.05f, 0.04f); // warm interior dark

            CameraFollow2D follow = cam.GetComponent<CameraFollow2D>();
            if (follow == null) follow = cam.gameObject.AddComponent<CameraFollow2D>();
            follow.SetTarget(target);

            PixelCameraSetup.Apply(cam, assetsPPU: 32, refResolutionX: 480, refResolutionY: 270);
        }
    }
}
