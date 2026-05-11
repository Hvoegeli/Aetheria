using UnityEngine;
using Aetheria.Inventory;
using Aetheria.Save;
using Aetheria.World;

namespace Aetheria.UI
{
    /// <summary>
    /// IMGUI trading panel: two columns showing merchant inventory (left) and
    /// player inventory (right). Click a merchant row to buy at base price;
    /// click a player row to sell at <see cref="ItemCatalog.SellPercent"/>%.
    /// Esc closes. Smoke-test only — replace with proper UGUI/TMP UI when art
    /// lands.
    /// </summary>
    public class TradingPanel : MonoBehaviour
    {
        private static TradingPanel _instance;
        public static TradingPanel Instance => _instance;

        private MerchantNPC _merchant;
        private bool _open;
        private string _flash;
        private float _flashUntil;
        private Vector2 _scrollMerchant;
        private Vector2 _scrollPlayer;

        public bool IsOpen => _open;

        private void Awake()
        {
            if (_instance != null && _instance != this) { Destroy(gameObject); return; }
            _instance = this;
        }

        public void OpenWith(MerchantNPC merchant)
        {
            _merchant = merchant;
            _open = true;
        }

        public void Close()
        {
            _open = false;
            _merchant = null;
        }

        private void Update()
        {
            if (!_open) return;
            if (Input.GetKeyDown(KeyCode.Escape)) Close();
        }

        private void OnGUI()
        {
            if (!_open || _merchant == null) return;

            float w = Mathf.Min(900f, Screen.width - 60f);
            float h = Mathf.Min(500f, Screen.height - 80f);
            float x = (Screen.width - w) / 2f;
            float y = (Screen.height - h) / 2f;

            DrawBackdrop(x, y, w, h);
            DrawHeader(x, y, w);

            float colW = (w - 60f) / 2f;
            float colH = h - 90f;
            DrawMerchantColumn(x + 20f, y + 60f, colW, colH);
            DrawPlayerColumn(x + 40f + colW, y + 60f, colW, colH);

            DrawFooter(x, y + h - 28f, w);

            if (!string.IsNullOrEmpty(_flash) && Time.unscaledTime < _flashUntil)
            {
                DrawFlash(x, y + h - 60f, w);
            }
        }

        private void DrawBackdrop(float x, float y, float w, float h)
        {
            GUI.color = new Color(0f, 0f, 0f, 0.85f);
            GUI.DrawTexture(new Rect(x, y, w, h), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        private void DrawHeader(float x, float y, float w)
        {
            GUIStyle nameStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 20,
                fontStyle = FontStyle.Bold,
                normal = { textColor = new Color(0.95f, 0.85f, 0.55f) },
            };
            GUIStyle goldStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 16,
                alignment = TextAnchor.MiddleRight,
                normal = { textColor = new Color(1f, 0.92f, 0.50f) },
            };
            int gold = SaveRepository.Instance.GetGold();
            GUI.Label(new Rect(x + 16f, y + 14f, w - 32f, 28f), _merchant.DisplayName, nameStyle);
            GUI.Label(new Rect(x + 16f, y + 14f, w - 32f, 28f), $"Your Gold: {gold}", goldStyle);
        }

        private void DrawMerchantColumn(float x, float y, float w, float h)
        {
            DrawColumnHeader(x, y, w, "MERCHANT'S WARES");

            Rect viewRect = new Rect(x, y + 24f, w, h - 24f);
            float contentH = Mathf.Max(viewRect.height, _merchant.StockReadonly.Count * 38f + 8f);
            _scrollMerchant = GUI.BeginScrollView(viewRect, _scrollMerchant, new Rect(0, 0, w - 16f, contentH));

            float rowY = 4f;
            for (int i = 0; i < _merchant.StockReadonly.Count; i++)
            {
                MerchantNPC.Stock stock = _merchant.StockReadonly[i];
                Item item = ItemCatalog.Get(stock.ItemId);
                if (item == null) continue;
                string label = $"{item.DisplayName} ×{stock.Quantity}    [Buy: {item.BasePrice}g]";
                if (GUI.Button(new Rect(2f, rowY, w - 22f, 32f), label))
                {
                    TryBuyFromMerchant(item);
                }
                rowY += 36f;
            }

            GUI.EndScrollView();
        }

        private void DrawPlayerColumn(float x, float y, float w, float h)
        {
            DrawColumnHeader(x, y, w, "YOUR INVENTORY");

            GameState state = SaveRepository.Instance.Load();
            Rect viewRect = new Rect(x, y + 24f, w, h - 24f);
            float contentH = Mathf.Max(viewRect.height, state.Inventory.Count * 38f + 8f);
            _scrollPlayer = GUI.BeginScrollView(viewRect, _scrollPlayer, new Rect(0, 0, w - 16f, contentH));

            float rowY = 4f;
            for (int i = 0; i < state.Inventory.Count; i++)
            {
                InventoryEntry entry = state.Inventory[i];
                Item item = ItemCatalog.Get(entry.ItemId);
                if (item == null) continue;
                int sell = ItemCatalog.SellPrice(item);
                string label = $"{item.DisplayName} ×{entry.Quantity}    [Sell: {sell}g]";
                if (GUI.Button(new Rect(2f, rowY, w - 22f, 32f), label))
                {
                    TrySellToMerchant(item);
                }
                rowY += 36f;
            }

            GUI.EndScrollView();
        }

        private void DrawColumnHeader(float x, float y, float w, string text)
        {
            GUIStyle s = new GUIStyle(GUI.skin.label)
            {
                fontSize = 14,
                fontStyle = FontStyle.Bold,
                normal = { textColor = new Color(0.85f, 0.85f, 0.95f) },
            };
            GUI.Label(new Rect(x, y, w, 24f), text, s);
        }

        private void DrawFooter(float x, float y, float w)
        {
            GUIStyle s = new GUIStyle(GUI.skin.label)
            {
                fontSize = 13,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = new Color(0.7f, 0.7f, 0.7f) },
            };
            GUI.Label(new Rect(x, y, w, 20f), "Click an item to buy / sell.    [Esc] Close", s);
        }

        private void DrawFlash(float x, float y, float w)
        {
            GUIStyle s = new GUIStyle(GUI.skin.label)
            {
                fontSize = 14,
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold,
                normal = { textColor = new Color(0.85f, 1f, 0.75f) },
            };
            GUI.Label(new Rect(x, y, w, 22f), _flash, s);
        }

        private void TryBuyFromMerchant(Item item)
        {
            if (!SaveRepository.Instance.SpendGold(item.BasePrice))
            {
                Flash($"Not enough gold for {item.DisplayName}.");
                return;
            }
            if (!_merchant.TryBuy(item.Id, 1))
            {
                // Refund — merchant ran out somehow.
                SaveRepository.Instance.EarnGold(item.BasePrice);
                Flash($"{_merchant.DisplayName} is out of {item.DisplayName}.");
                return;
            }
            SaveRepository.Instance.AddItem(item.Id, 1);
            Flash($"Bought {item.DisplayName} for {item.BasePrice}g.");
        }

        private void TrySellToMerchant(Item item)
        {
            if (!SaveRepository.Instance.RemoveItem(item.Id, 1))
            {
                Flash($"You have no {item.DisplayName}.");
                return;
            }
            int sell = ItemCatalog.SellPrice(item);
            SaveRepository.Instance.EarnGold(sell);
            _merchant.TakeFromPlayer(item.Id, 1);
            Flash($"Sold {item.DisplayName} for {sell}g.");
        }

        private void Flash(string msg)
        {
            _flash = msg;
            _flashUntil = Time.unscaledTime + 2.0f;
        }
    }
}
