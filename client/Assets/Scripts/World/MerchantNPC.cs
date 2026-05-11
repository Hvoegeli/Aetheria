using System.Collections.Generic;
using UnityEngine;
using Aetheria.Inventory;

namespace Aetheria.World
{
    /// <summary>
    /// A merchant NPC. Talking to them opens the TradingPanel instead of the
    /// regular DialoguePanel. Has an inventory of items + quantities; the
    /// merchant's gold pool is unbounded for the smoke test (real economy
    /// per PRD §14 lands at TASK-0203).
    /// </summary>
    public class MerchantNPC : NPC
    {
        [System.Serializable]
        public class Stock
        {
            public string ItemId;
            public int Quantity;
        }

        [SerializeField] private List<Stock> _stock = new();

        public IReadOnlyList<Stock> StockReadonly => _stock;

        public void ConfigureMerchant(string id, string displayName, IEnumerable<Stock> stock, IEnumerable<string> dialogueLines)
        {
            Configure(id, displayName, dialogueLines);
            _stock.Clear();
            if (stock != null) _stock.AddRange(stock);
        }

        public bool TryBuy(string itemId, int qty = 1)
        {
            Stock entry = _stock.Find(s => s.ItemId == itemId);
            if (entry == null || entry.Quantity < qty) return false;
            entry.Quantity -= qty;
            if (entry.Quantity <= 0) _stock.Remove(entry);
            return true;
        }

        public void TakeFromPlayer(string itemId, int qty = 1)
        {
            Stock existing = _stock.Find(s => s.ItemId == itemId);
            if (existing != null) existing.Quantity += qty;
            else _stock.Add(new Stock { ItemId = itemId, Quantity = qty });
        }
    }
}
