using System.Collections.Generic;
using UnityEngine;

namespace LegacyOfWar.City
{
    [CreateAssetMenu(fileName = "BuildingDefinition", menuName = "LegacyOfWar/Building Definition")]
    public class BuildingDefinition : ScriptableObject
    {
        public BuildingType type;
        public BuildingCategory category;
        public string displayName;
        [TextArea] public string description;
        public Sprite icon;
        public List<BuildingLevelData> levels = new List<BuildingLevelData>();

        public int MaxLevel => levels.Count > 0 ? levels[levels.Count - 1].level : 0;

        public BuildingLevelData GetLevelData(int level)
        {
            for (var i = 0; i < levels.Count; i++)
            {
                if (levels[i].level == level)
                {
                    return levels[i];
                }
            }
            return null;
        }
    }
}
