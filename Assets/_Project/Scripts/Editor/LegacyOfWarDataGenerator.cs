using System;
using System.Collections.Generic;
using System.IO;
using LegacyOfWar.City;
using LegacyOfWar.Economy;
using LegacyOfWar.Military;
using UnityEditor;
using UnityEngine;

namespace LegacyOfWar.EditorTools
{
    /// <summary>
    /// Generates a full, playable-if-not-final set of BuildingDefinition/TroopDefinition
    /// data assets from formulas, so you don't have to hand-enter dozens of numbers to get
    /// a testable loop running. Rerunning updates the same assets in place (matched by file
    /// path) rather than creating duplicates, so references already assigned in the Inspector
    /// (e.g. CityGrid's Building Catalog field) survive a rerun. Every number here is a
    /// starting point -- see README "What's actually built" for the tuning caveat.
    /// </summary>
    public static class LegacyOfWarDataGenerator
    {
        private const string DataRoot = "Assets/_Project/Data";
        private const string BuildingsFolder = DataRoot + "/Buildings";
        private const string TroopsFolder = DataRoot + "/Troops";
        private const int BuildingLevelCount = 10;
        private const int TroopTierCount = 5;

        private static readonly Dictionary<BuildingType, BuildingCategory> BuildingCategoryMap = new Dictionary<BuildingType, BuildingCategory>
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

        private static readonly Dictionary<BuildingType, string> BuildingDisplayNames = new Dictionary<BuildingType, string>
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

        private class TroopBaseStats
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

        [MenuItem("LegacyOfWar/Generate Default Game Data")]
        public static void GenerateDefaultGameData()
        {
            EnsureFolder(DataRoot);
            EnsureFolder(BuildingsFolder);
            EnsureFolder(TroopsFolder);

            var buildingDefinitions = new List<BuildingDefinition>();
            foreach (var pair in BuildingCategoryMap)
            {
                var type = pair.Key;
                var category = pair.Value;
                var definition = CreateOrLoadAsset<BuildingDefinition>($"{BuildingsFolder}/{type}.asset");
                definition.type = type;
                definition.category = category;
                definition.displayName = BuildingDisplayNames[type];
                definition.levels = GenerateBuildingLevels(type, category);
                EditorUtility.SetDirty(definition);
                buildingDefinitions.Add(definition);
            }

            var buildingCatalog = CreateOrLoadAsset<BuildingCatalog>($"{DataRoot}/BuildingCatalog.asset");
            buildingCatalog.definitions = buildingDefinitions;
            EditorUtility.SetDirty(buildingCatalog);

            var troopDefinitions = new List<TroopDefinition>();
            foreach (var baseStats in TroopBaseStatsTable)
            {
                var definition = CreateOrLoadAsset<TroopDefinition>($"{TroopsFolder}/{baseStats.type}.asset");
                definition.type = baseStats.type;
                definition.displayName = baseStats.namePrefix;
                definition.tiers = GenerateTroopTiers(baseStats);
                EditorUtility.SetDirty(definition);
                troopDefinitions.Add(definition);
            }

            var troopCatalog = CreateOrLoadAsset<TroopCatalog>($"{DataRoot}/TroopCatalog.asset");
            troopCatalog.definitions = troopDefinitions;
            EditorUtility.SetDirty(troopCatalog);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Selection.activeObject = buildingCatalog;
            EditorGUIUtility.PingObject(buildingCatalog);

            Debug.Log(
                $"LegacyOfWar: generated {buildingDefinitions.Count} building definitions and " +
                $"{troopDefinitions.Count} troop definitions under {DataRoot}. Assign " +
                "BuildingCatalog.asset to CityGrid's Building Catalog field and TroopCatalog.asset " +
                "to TroopManager's Troop Catalog field in your boot scene.");
        }

        private static List<BuildingLevelData> GenerateBuildingLevels(BuildingType type, BuildingCategory category)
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

        private static List<ResourceAmount> GenerateBuildingCost(int level)
        {
            var growth = Math.Pow(1.6, level - 1);
            return new List<ResourceAmount>
            {
                new ResourceAmount(ResourceType.Lumber, (long)(150 * growth)),
                new ResourceAmount(ResourceType.Ore, (long)(100 * growth)),
                new ResourceAmount(ResourceType.Gold, (long)(20 * growth))
            };
        }

        private static List<TroopTierData> GenerateTroopTiers(TroopBaseStats baseStats)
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
                    displayName = $"{baseStats.namePrefix} T{tier}",
                    attack = (int)(baseStats.baseAttack * statGrowth),
                    defense = (int)(baseStats.baseDefense * statGrowth),
                    health = (int)(baseStats.baseHealth * statGrowth),
                    loadCapacity = (int)(baseStats.baseLoad * mildGrowth),
                    speed = (float)(baseStats.baseSpeed * mildGrowth),
                    trainTimeSecondsPerUnit = (float)(baseStats.baseTrainTime * timeGrowth),
                    requiredBuilding = baseStats.requiredBuilding,
                    requiredBuildingLevel = 1 + (tier - 1) * 2,
                    trainCostPerUnit = ScaleCost(baseStats.baseCost, costGrowth)
                });
            }
            return tiers;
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

        private static T CreateOrLoadAsset<T>(string path) where T : ScriptableObject
        {
            var existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing != null)
            {
                return existing;
            }

            var asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
            {
                return;
            }

            var parent = Path.GetDirectoryName(path)?.Replace('\\', '/');
            var folderName = Path.GetFileName(path);

            if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent))
            {
                EnsureFolder(parent);
            }

            AssetDatabase.CreateFolder(parent, folderName);
        }
    }
}
