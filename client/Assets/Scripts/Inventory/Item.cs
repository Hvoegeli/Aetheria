using System;
using System.Collections.Generic;

namespace Aetheria.Inventory
{
    /// <summary>
    /// Placeholder item definition for the smoke-test trading loop.
    /// Real items will eventually load from <c>seed/items.json</c> and follow
    /// the schema in <c>schemas/types.ts</c>. This keeps the prototype tight
    /// — no JSON import, no validator dependency.
    /// </summary>
    [Serializable]
    public class Item
    {
        public string Id;
        public string DisplayName;
        public ItemCategory Category;
        public int BasePrice;
        public string Description;
    }

    public enum ItemCategory
    {
        Weapon,
        Armor,
        Consumable,
        Food,
        Ingredient,
        Trinket,
        Quest,
    }

    /// <summary>
    /// Static catalog of placeholder items. Lookup by id.
    /// Sell price = 50% of base (rounded down) per smoke-test economy.
    /// </summary>
    public static class ItemCatalog
    {
        public const int SellPercent = 50;

        public static readonly Dictionary<string, Item> All = new()
        {
            ["weapon-shortsword"] = new Item { Id = "weapon-shortsword", DisplayName = "Shortsword", Category = ItemCategory.Weapon, BasePrice = 25, Description = "A serviceable smith-made shortsword." },
            ["weapon-quarterstaff"] = new Item { Id = "weapon-quarterstaff", DisplayName = "Oak Quarterstaff", Category = ItemCategory.Weapon, BasePrice = 12, Description = "Banded oak. Light and balanced." },
            ["weapon-dagger"] = new Item { Id = "weapon-dagger", DisplayName = "Dagger", Category = ItemCategory.Weapon, BasePrice = 8, Description = "Cheap iron, good edge." },
            ["armor-padded"] = new Item { Id = "armor-padded", DisplayName = "Padded Tunic", Category = ItemCategory.Armor, BasePrice = 15, Description = "Wool padding under canvas. Better than nothing." },
            ["potion-minor-heal"] = new Item { Id = "potion-minor-heal", DisplayName = "Minor Healing Potion", Category = ItemCategory.Consumable, BasePrice = 8, Description = "Restores a small amount of health." },
            ["potion-stamina"] = new Item { Id = "potion-stamina", DisplayName = "Stamina Draught", Category = ItemCategory.Consumable, BasePrice = 10, Description = "Cuts through fatigue for an hour." },
            ["food-bread"] = new Item { Id = "food-bread", DisplayName = "Loaf of Bread", Category = ItemCategory.Food, BasePrice = 2, Description = "A day's bread. Cheap, filling." },
            ["food-stew"] = new Item { Id = "food-stew", DisplayName = "Bowl of Stew", Category = ItemCategory.Food, BasePrice = 4, Description = "Hot from the inn's kitchen." },
            ["ingredient-iron-ore"] = new Item { Id = "ingredient-iron-ore", DisplayName = "Iron Ore", Category = ItemCategory.Ingredient, BasePrice = 5, Description = "Crude ore from the mine. Smith pays for it." },
            ["ingredient-herb"] = new Item { Id = "ingredient-herb", DisplayName = "Mountain Herb", Category = ItemCategory.Ingredient, BasePrice = 3, Description = "Bitter root used in healing draughts." },
            ["trinket-charm"] = new Item { Id = "trinket-charm", DisplayName = "Halgrim's-Anvil Charm", Category = ItemCategory.Trinket, BasePrice = 6, Description = "Smith-blessed iron knot. Says you grew up here." },
            ["armor-leather-brigandine"] = new Item { Id = "armor-leather-brigandine", DisplayName = "Leather Brigandine", Category = ItemCategory.Armor, BasePrice = 30, Description = "Studded leather. Stops a knife, slows an axe." },
            ["tool-smith-hammer"] = new Item { Id = "tool-smith-hammer", DisplayName = "Smith's Hammer", Category = ItemCategory.Trinket, BasePrice = 18, Description = "Volundr's spare. Heavy. Comes with a story." },
            ["quest.foremans-bauble"] = new Item { Id = "quest.foremans-bauble", DisplayName = "Strange Bauble", Category = ItemCategory.Quest, BasePrice = 0, Description = "Found on the foreman. Cold to the touch, even down here. You don't recognize the make." },
        };

        public static Item Get(string id)
        {
            return All.TryGetValue(id, out Item item) ? item : null;
        }

        public static int SellPrice(Item item)
        {
            if (item == null) return 0;
            return Math.Max(1, (item.BasePrice * SellPercent) / 100);
        }
    }
}
