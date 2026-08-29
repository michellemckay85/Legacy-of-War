using System;
using System.Collections.Generic;
using LegacyOfWar.City;
using LegacyOfWar.Economy;
using LegacyOfWar.Military;
using UnityEngine;

namespace LegacyOfWar.Core
{
    /// <summary>
    /// Shared formulas and runtime fallbacks for building/troop catalogs and the
    /// default city layout. Used by the Editor generator and by CityGrid /
    /// TroopManager when Inspector references are unset, so a boot scene with
    /// bare manager components can still run a playable loop.
    /// </summary>
    public static class DefaultGameData
    {
        public const int BuildingLevelCount = 10;
        public const int TroopTierCount = 5;

        public static readonly List<BuildingType> DefaultSlotLayout = new List<BuildingType>
        {
            BuildingType.Capitol,
            BuildingType.Farm,
            BuildingType.Sawmill,
            BuildingType.Mine,
            BuildingType.GoldMine,
            BuildingType.Warehouse,
            BuildingType.Barracks,
            BuildingType.ArcheryRange,
            BuildingType.Stable,
            BuildingType.Workshop,
            BuildingType.Wall,
            BuildingType.Hospital,
            BuildingType.Academy,
            BuildingType.Embassy
        };

        private static readonly Dictionary<BuildingType, BuildingCategory> BuildingCategoryMap =
            new Dictionary<BuildingType, BuildingCategory>
            {
                { BuildingType.Capitol, BuildingCategory.HeadquartersLike },
                { BuildingType.Farm, BuildingCategory.ResourceProduction },
                { BuildingType.Sawmill, BuildingCategory.ResourceProduction },
                { BuildingType.Mine, BuildingCategory.ResourceProduction },
                { BuildingType.GoldMine, BuildingCategory.ResourceProduction },
                { BuildingType.Warehouse, BuildingCategory.Storage },
                { BuildingType.Barracks, BuildingCategory.TroopTraining },
                { BuildingType.ArcheryRange, BuildingCategory.TroopTraining },
                { BuildingType.Stable, BuildingCategory.TroopTraining },
                { BuildingType.Workshop, BuildingCategory.TroopTraining },
                { BuildingType.Wall, BuildingCategory.Defense },
                { BuildingType.Hospital, BuildingCategory.Support },
                { BuildingType.Academy, BuildingCategory.Support },
                { BuildingType.Embassy, BuildingCategory.Support }
            };

        private static readonly Dictionary<BuildingType, string> BuildingDisplayNames =
            new Dictionary<BuildingType, string>
            {
                { BuildingType.Capitol, "Capitol" },
                { BuildingType.Farm, "Farm" },
                { BuildingType.Sawmill, "Sawmill" },
                { BuildingType.Mine, "Ore Mine" },
                { BuildingType.GoldMine, "Gold Mine" },
                { BuildingType.Warehouse, "Warehouse" },
                { BuildingType.Barracks, "Barracks" },
                { BuildingType.ArcheryRange, "Archery Range" },
                { BuildingType.Stable, "Stable" },
                { BuildingType.Workshop, "Siege Workshop" },
                { BuildingType.Wall, "Wall" },
                { BuildingType.Hospital, "Hospital" },
                { BuildingType.Academy, "Academy" },
                { BuildingType.Embassy, "Embassy" }
            };

        private sealed class TroopBaseStats
        {
            public TroopType type;
            public BuildingType requiredBuilding;
            public string namePrefix;
            public int baseAttack;
            public int baseDefense;
            public int baseHealth;
            public int baseLoad;
            public float baseSpeed;
            public float baseTrainTime;
            public List<ResourceAmount> baseCost;
        }

        private static readonly List<TroopBaseStats> TroopBaseStatsTable = new List<TroopBaseStats>
        {
            new TroopBaseStats
            {
                type = TroopType.Infantry,
                requiredBuilding = BuildingType.Barracks,
                namePrefix = "Infantry",
                baseAttack = 8,
                baseDefense = 12,
                baseHealth = 30,
                baseLoad = 10,
                baseSpeed = 1.0f,
                baseTrainTime = 4f,
                baseCost = new List<ResourceAmount>
                {
                    new ResourceAmount(ResourceType.Food, 15),
                    new ResourceAmount(ResourceType.Ore, 10)
                }
            },
            new TroopBaseStats
            {
                type = TroopType.Ranged,
                requiredBuilding = BuildingType.ArcheryRange,
                namePrefix = "Archer",
                baseAttack = 14,
                baseDefense = 6,
                baseHealth = 22,
                baseLoad = 8,
                baseSpeed = 1.0f,
                baseTrainTime = 5f,
                baseCost = new List<ResourceAmount>
                {
                    new ResourceAmount(ResourceType.Food, 15),
                    new ResourceAmount(ResourceType.Lumber, 15)
                }
            },
            new TroopBaseStats
            {
                type = TroopType.Cavalry,
                requiredBuilding = BuildingType.Stable,
                namePrefix = "Cavalry",
                baseAttack = 10,
                baseDefense = 8,
                baseHealth = 28,
                baseLoad = 20,
                baseSpeed = 2.0f,
                baseTrainTime = 8f,
                baseCost = new List<ResourceAmount>
                {
                    new ResourceAmount(ResourceType.Food, 25),
                    new ResourceAmount(ResourceType.Ore, 20),
                    new ResourceAmount(ResourceType.Gold, 5)
                }
            },
            new TroopBaseStats
            {
                type = TroopType.Siege,
                requiredBuilding = BuildingType.Workshop,
                namePrefix = "Siege Engine",
                baseAttack = 20,
                baseDefense = 4,
                baseHealth = 40,
                baseLoad = 5,
                baseSpeed = 0.5f,
                baseTrainTime = 15f,
                baseCost = new List<ResourceAmount>
                {
                    new ResourceAmount(ResourceType.Lumber, 30),
                    new ResourceAmount(ResourceType.Ore, 30),
                    new ResourceAmount(ResourceType.Gold, 10)
                }
            }
        };

        public static BuildingCategory GetCategory(BuildingType type)
        {
            return BuildingCategoryMap.TryGetValue(type, out var category)
                ? category
                : BuildingCategory.Support;
        }

        public static string GetBuildingDisplayName(BuildingType type)
        {
            return BuildingDisplayNames.TryGetValue(type, out var name) ? name : type.ToString();
        }

        public static BuildingCatalog CreateBuildingCatalog()
        {
            var catalog = ScriptableObject.CreateInstance<BuildingCatalog>();
            catalog.definitions = new List<BuildingDefinition>();
            foreach (var pair in BuildingCategoryMap)
            {
                catalog.definitions.Add(CreateBuildingDefinition(pair.Key, pair.Value));
            }
            return catalog;
        }

        public static BuildingDefinition CreateBuildingDefinition(BuildingType type, BuildingCategory category)
        {
            var definition = ScriptableObject.CreateInstance<BuildingDefinition>();
            definition.type = type;
            definition.category = category;
            definition.displayName = GetBuildingDisplayName(type);
            definition.levels = GenerateBuildingLevels(type, category);
            return definition;
        }

        public static TroopCatalog CreateTroopCatalog()
        {
            var catalog = ScriptableObject.CreateInstance<TroopCatalog>();
            catalog.definitions = new List<TroopDefinition>();
            foreach (var baseStats in TroopBaseStatsTable)
            {
                catalog.definitions.Add(CreateTroopDefinition(baseStats));
            }
            return catalog;
        }

        public static List<BuildingLevelData> GenerateBuildingLevels(BuildingType type, BuildingCategory category)
        {
            var levels = new List<BuildingLevelData>();
            for (var level = 1; level <= BuildingLevelCount; level++)
            {
                var data = new BuildingLevelData
                {
                    level = level,
                    upgradeTimeSeconds = Mathf.Round(60f * Mathf.Pow(1.5f, level - 1)),
                    upgradeCost = GenerateBuildingCost(level)
                };

                switch (category)
                {
                    case BuildingCategory.HeadquartersLike:
                        // Extra builder every 5 Capitol levels (level 5 and 10).
                        data.builderSlotsUnlocked = 1 + (level / 5);
                        break;
                    case BuildingCategory.ResourceProduction:
                        data.productionPerHour = 100.0 * Math.Pow(1.35, level - 1);
                        break;
                    case BuildingCategory.Storage:
                        data.storageCapacityBonus = (long)(1000 * Math.Pow(1.4, level - 1));
                        break;
                    case BuildingCategory.Defense:
                        data.defenseBonusPercent = 5f * level;
                        break;
                    case BuildingCategory.Support:
                        if (type == BuildingType.Hospital)
                        {
                            data.hospitalCapacity = (int)(200 * Math.Pow(1.3, level - 1));
                        }
                        break;
                }

                levels.Add(data);
            }
            return levels;
        }

        public static List<ResourceAmount> GenerateBuildingCost(int level)
        {
            var growth = Math.Pow(1.6, level - 1);
            return new List<ResourceAmount>
            {
                new ResourceAmount(ResourceType.Lumber, (long)(150 * growth)),
                new ResourceAmount(ResourceType.Ore, (long)(100 * growth)),
                new ResourceAmount(ResourceType.Gold, (long)(20 * growth))
            };
        }

        public static List<TroopTierData> GenerateTroopTiers(
            TroopType type,
            BuildingType requiredBuilding,
            string namePrefix,
            int baseAttack,
            int baseDefense,
            int baseHealth,
            int baseLoad,
            float baseSpeed,
            float baseTrainTime,
            List<ResourceAmount> baseCost)
        {
            var tiers = new List<TroopTierData>();
            for (var tier = 1; tier <= TroopTierCount; tier++)
            {
                var statGrowth = Math.Pow(1.7, tier - 1);
                var mildGrowth = Math.Pow(1.15, tier - 1);
                var costGrowth = Math.Pow(1.5, tier - 1);
                var timeGrowth = Math.Pow(1.3, tier - 1);

                tiers.Add(new TroopTierData
                {
                    tier = tier,
                    displayName = $"{namePrefix} T{tier}",
                    attack = (int)(baseAttack * statGrowth),
                    defense = (int)(baseDefense * statGrowth),
                    health = (int)(baseHealth * statGrowth),
                    loadCapacity = (int)(baseLoad * mildGrowth),
                    speed = (float)(baseSpeed * mildGrowth),
                    trainTimeSecondsPerUnit = (float)(baseTrainTime * timeGrowth),
                    requiredBuilding = requiredBuilding,
                    requiredBuildingLevel = 1 + (tier - 1) * 2,
                    trainCostPerUnit = ScaleCost(baseCost, costGrowth)
                });
            }
            return tiers;
        }

        public static IEnumerable<(TroopType type, BuildingType requiredBuilding, string namePrefix, int baseAttack, int baseDefense, int baseHealth, int baseLoad, float baseSpeed, float baseTrainTime, List<ResourceAmount> baseCost)> EnumerateTroopBases()
        {
            foreach (var baseStats in TroopBaseStatsTable)
            {
                yield return (
                    baseStats.type,
                    baseStats.requiredBuilding,
                    baseStats.namePrefix,
                    baseStats.baseAttack,
                    baseStats.baseDefense,
                    baseStats.baseHealth,
                    baseStats.baseLoad,
                    baseStats.baseSpeed,
                    baseStats.baseTrainTime,
                    baseStats.baseCost);
            }
        }

        public static IEnumerable<KeyValuePair<BuildingType, BuildingCategory>> EnumerateBuildings()
        {
            foreach (var pair in BuildingCategoryMap)
            {
                yield return pair;
            }
        }

        private static TroopDefinition CreateTroopDefinition(TroopBaseStats baseStats)
        {
            var definition = ScriptableObject.CreateInstance<TroopDefinition>();
            definition.type = baseStats.type;
            definition.displayName = baseStats.namePrefix;
            definition.tiers = GenerateTroopTiers(
                baseStats.type,
                baseStats.requiredBuilding,
                baseStats.namePrefix,
                baseStats.baseAttack,
                baseStats.baseDefense,
                baseStats.baseHealth,
                baseStats.baseLoad,
                baseStats.baseSpeed,
                baseStats.baseTrainTime,
                baseStats.baseCost);
            return definition;
        }

        private static List<ResourceAmount> ScaleCost(List<ResourceAmount> baseCost, double growth)
        {
            var result = new List<ResourceAmount>();
            foreach (var cost in baseCost)
            {
                result.Add(new ResourceAmount(cost.type, (long)Math.Max(1, cost.amount * growth)));
            }
            return result;
        }
    }
}
