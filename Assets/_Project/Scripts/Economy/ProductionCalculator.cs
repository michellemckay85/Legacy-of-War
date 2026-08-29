using System.Collections.Generic;
using LegacyOfWar.City;
using LegacyOfWar.Monetization;

namespace LegacyOfWar.Economy
{
    public static class ProductionCalculator
    {
        private static readonly Dictionary<BuildingType, ResourceType> ProducerMap = new Dictionary<BuildingType, ResourceType>
        {
            { BuildingType.Farm, ResourceType.Food },
            { BuildingType.Sawmill, ResourceType.Lumber },
            { BuildingType.Mine, ResourceType.Ore },
            { BuildingType.GoldMine, ResourceType.Gold }
        };

        public static Dictionary<ResourceType, double> CalculateRatesPerHour(CityGrid cityGrid)
        {
            var rates = new Dictionary<ResourceType, double>
            {
                { ResourceType.Food, 0 },
                { ResourceType.Lumber, 0 },
                { ResourceType.Ore, 0 },
                { ResourceType.Gold, 0 }
            };

            if (cityGrid == null)
            {
                return rates;
            }

            var vipMultiplier = VipBonuses.ProductionMultiplier(VipBonuses.CurrentVip());

            foreach (var building in cityGrid.Buildings)
            {
                if (!building.IsBuilt || !ProducerMap.TryGetValue(building.type, out var resourceType))
                {
                    continue;
                }

                var definition = cityGrid.GetDefinition(building.type);
                var levelData = definition != null ? definition.GetLevelData(building.level) : null;
                if (levelData != null)
                {
                    rates[resourceType] += levelData.productionPerHour * vipMultiplier;
                }
            }

            return rates;
        }
    }
}
