using System;
using System.Collections.Generic;
using System.IO;
using LegacyOfWar.City;
using LegacyOfWar.Core;
using LegacyOfWar.Military;
using UnityEditor;
using UnityEngine;

namespace LegacyOfWar.EditorTools
{
    /// <summary>
    /// Generates BuildingDefinition/TroopDefinition assets from DefaultGameData
    /// formulas. Rerunning updates the same assets in place so Inspector refs survive.
    /// </summary>
    public static class LegacyOfWarDataGenerator
    {
        private const string DataRoot = "Assets/_Project/Data";
        private const string BuildingsFolder = DataRoot + "/Buildings";
        private const string TroopsFolder = DataRoot + "/Troops";

        [MenuItem("LegacyOfWar/Generate Default Game Data")]
        public static void GenerateDefaultGameData()
        {
            EnsureFolder(DataRoot);
            EnsureFolder(BuildingsFolder);
            EnsureFolder(TroopsFolder);

            var buildingDefinitions = new List<BuildingDefinition>();
            foreach (var pair in DefaultGameData.EnumerateBuildings())
            {
                var type = pair.Key;
                var category = pair.Value;
                var definition = CreateOrLoadAsset<BuildingDefinition>($"{BuildingsFolder}/{type}.asset");
                definition.type = type;
                definition.category = category;
                definition.displayName = DefaultGameData.GetBuildingDisplayName(type);
                definition.levels = DefaultGameData.GenerateBuildingLevels(type, category);
                EditorUtility.SetDirty(definition);
                buildingDefinitions.Add(definition);
            }

            var buildingCatalog = CreateOrLoadAsset<BuildingCatalog>($"{DataRoot}/BuildingCatalog.asset");
            buildingCatalog.definitions = buildingDefinitions;
            EditorUtility.SetDirty(buildingCatalog);

            var troopDefinitions = new List<TroopDefinition>();
            foreach (var baseStats in DefaultGameData.EnumerateTroopBases())
            {
                var definition = CreateOrLoadAsset<TroopDefinition>($"{TroopsFolder}/{baseStats.type}.asset");
                definition.type = baseStats.type;
                definition.displayName = baseStats.namePrefix;
                definition.tiers = DefaultGameData.GenerateTroopTiers(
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
                "to TroopManager's Troop Catalog field in your boot scene (or leave them empty to " +
                "use the runtime DefaultGameData fallback).");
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
