using System;
using System.Collections.Generic;

namespace LegacyOfWar.City
{
    [Serializable]
    public class BuildingSaveEntry
    {
        public int slotIndex;
        public BuildingType buildingType;
        public int level;
    }

    [Serializable]
    public class CitySaveData
    {
        public List<BuildingSaveEntry> buildings = new List<BuildingSaveEntry>();
        public List<BuildQueueEntry> activeUpgrades = new List<BuildQueueEntry>();
        public int builderSlotsOwned = 1;
    }
}
