using System;
using System.Collections.Generic;
using LegacyOfWar.City;
using LegacyOfWar.Economy;

namespace LegacyOfWar.Military
{
    [Serializable]
    public class TroopTierData
    {
        public int tier = 1;
        public string displayName;
        public int attack;
        public int defense;
        public int health;
        public int loadCapacity;
        public float speed = 1f;
        public float trainTimeSecondsPerUnit = 5f;
        public List<ResourceAmount> trainCostPerUnit = new List<ResourceAmount>();
        public BuildingType requiredBuilding;
        public int requiredBuildingLevel = 1;
    }
}
