using System.Collections.Generic;
using UnityEngine.Purchasing;

namespace LegacyOfWar.Monetization
{
    public class IAPProductDefinition
    {
        public string id;
        public ProductType type;
        public long gemsGranted;
        public string displayName;
    }

    public static class IAPCatalog
    {
        public static readonly List<IAPProductDefinition> Products = new List<IAPProductDefinition>
        {
            new IAPProductDefinition { id = IAPProductIds.GemsSmall, type = ProductType.Consumable, gemsGranted = 80, displayName = "Handful of Gems" },
            new IAPProductDefinition { id = IAPProductIds.GemsMedium, type = ProductType.Consumable, gemsGranted = 500, displayName = "Pouch of Gems" },
            new IAPProductDefinition { id = IAPProductIds.GemsLarge, type = ProductType.Consumable, gemsGranted = 1200, displayName = "Chest of Gems" },
            new IAPProductDefinition { id = IAPProductIds.GemsMega, type = ProductType.Consumable, gemsGranted = 6500, displayName = "Vault of Gems" },
            new IAPProductDefinition { id = IAPProductIds.GemsSupreme, type = ProductType.Consumable, gemsGranted = 14000, displayName = "Warlord's Hoard" },
            new IAPProductDefinition { id = IAPProductIds.StarterPack, type = ProductType.NonConsumable, gemsGranted = 300, displayName = "Commander's Starter Pack" },
            new IAPProductDefinition { id = IAPProductIds.VipMonthly, type = ProductType.Subscription, gemsGranted = 0, displayName = "VIP Monthly" }
        };

        public static IAPProductDefinition Get(string id)
        {
            return Products.Find(p => p.id == id);
        }
    }
}
