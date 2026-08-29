using System;

namespace LegacyOfWar.City
{
    [Serializable]
    public class BuildingInstance
    {
        public BuildingType type;
        public int slotIndex;
        public int level;

        public BuildingInstance(BuildingType type, int slotIndex, int level)
        {
            this.type = type;
            this.slotIndex = slotIndex;
            this.level = level;
        }

        public bool IsBuilt => level > 0;
    }
}
