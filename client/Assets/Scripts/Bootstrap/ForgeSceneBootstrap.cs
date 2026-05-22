using UnityEngine;
using Aetheria.World;
using Aetheria.UI;

namespace Aetheria.Bootstrap
{
    /// <summary>
    /// Interior of Volundr's Forge. Dirt-floor workshop with Volundr at the
    /// anvil and an exit door. Volundr is the smith-merchant — talking to him
    /// opens the trading panel scoped to weapons / armor / smith goods.
    /// Note: the smith NPC's name changed from Halgrim → Volundr 2026-05-03;
    /// the deity Halgrim (smith-god in seed/deities.json) is unchanged. The
    /// shrine bell, anvil glyph, and Halgrim's-Anvil Charm still invoke the
    /// god, not the NPC.
    /// </summary>
    public class ForgeSceneBootstrap : MonoBehaviour
    {
        private GameObject _player;

        private const string MWTiles = "Art/miniature-world/Tiles/";

        private void Awake()
        {
            BuildInteriorFloor();
            BuildVolundr();
            BuildExitDoor();
            _player = BuildPlayer();
            BuildDialoguePanel();
            BuildTradingPanel();
            ConfigureMainCamera(_player.transform);
        }

        private void BuildInteriorFloor()
        {
            // Dirt + rocky-dirt for a forge-floor feel.
            Sprite dirt = Resources.Load<Sprite>(MWTiles + "Dirt Block 1");
            if (dirt == null) dirt = IsometricSpriteFactory.CreateDiamondTile(new Color(0.40f, 0.28f, 0.18f));

            Sprite dirtAlt = Resources.Load<Sprite>(MWTiles + "Dirt Block(Rocky )");
            if (dirtAlt == null) dirtAlt = IsometricSpriteFactory.CreateDiamondTile(new Color(0.36f, 0.24f, 0.16f));

            Transform floorRoot = new GameObject("Floor").transform;
            floorRoot.SetParent(transform, worldPositionStays: false);

            for (int tx = -4; tx <= 4; tx++)
            {
                for (int ty = -4; ty <= 4; ty++)
                {
                    Sprite chosen = ((tx + ty) & 1) == 0 ? dirt : dirtAlt;
                    GameObject t = new GameObject($"Tile_{tx}_{ty}");
                    t.transform.SetParent(floorRoot, worldPositionStays: false);
                    t.transform.position = IsometricGrid.TileToWorld(tx, ty, z: 0f);
                    SpriteRenderer r = t.AddComponent<SpriteRenderer>();
                    r.sprite = chosen;
                    r.sortingOrder = -500 - (tx + ty);
                }
            }
        }

        private void BuildVolundr()
        {
            int tx = 0;
            int ty = 2;
            GameObject root = new GameObject("NPC-volundr");
            root.transform.SetParent(transform, worldPositionStays: false);
            root.transform.position = IsometricGrid.TileToWorld(tx, ty, z: 0f);

            GameObject spriteGo = new GameObject("Sprite");
            spriteGo.transform.SetParent(root.transform, worldPositionStays: false);
            spriteGo.transform.localScale = Vector3.one * 0.6f;
            SpriteRenderer renderer = spriteGo.AddComponent<SpriteRenderer>();
            renderer.sprite = IsometricSpriteFactory.CreatePixelCharacter(
                VillagerOutfit.ForRole(VillagerRole.Smith,
                    skin: new Color(0.78f, 0.62f, 0.48f),
                    tunic: new Color(0.20f, 0.20f, 0.22f),
                    trousers: new Color(0.18f, 0.16f, 0.14f),
                    cape: new Color(0.15f, 0.12f, 0.10f),
                    accent: new Color(0.55f, 0.50f, 0.45f)));
            renderer.sortingOrder = Mathf.RoundToInt(-root.transform.position.y * 100f);

            MerchantNPC merchant = root.AddComponent<MerchantNPC>();
            merchant.ConfigureMerchant(
                id: "npc.volundr",
                displayName: "Volundr the Smith",
                stock: new[]
                {
                    new MerchantNPC.Stock { ItemId = "weapon-shortsword", Quantity = 2 },
                    new MerchantNPC.Stock { ItemId = "weapon-quarterstaff", Quantity = 1 },
                    new MerchantNPC.Stock { ItemId = "weapon-dagger", Quantity = 3 },
                    new MerchantNPC.Stock { ItemId = "armor-padded", Quantity = 2 },
                    new MerchantNPC.Stock { ItemId = "armor-leather-brigandine", Quantity = 1 },
                    new MerchantNPC.Stock { ItemId = "tool-smith-hammer", Quantity = 1 },
                    new MerchantNPC.Stock { ItemId = "ingredient-iron-ore", Quantity = 4 },
                },
                dialogueLines: new[] { "(merchant — talk opens trade)" });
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

        private void BuildTradingPanel()
        {
            GameObject panel = new GameObject("TradingPanel");
            panel.AddComponent<TradingPanel>();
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
            cam.backgroundColor = new Color(0.10f, 0.06f, 0.04f); // banked-fire ambient

            CameraFollow2D follow = cam.GetComponent<CameraFollow2D>();
            if (follow == null) follow = cam.gameObject.AddComponent<CameraFollow2D>();
            follow.SetTarget(target);

            PixelCameraSetup.Apply(cam, assetsPPU: 32, refResolutionX: 480, refResolutionY: 270);
        }
    }
}
