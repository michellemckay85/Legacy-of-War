using System;
using System.Collections.Generic;
using LegacyOfWar.Economy;
using UnityEngine;

namespace LegacyOfWar.City
{
    [Serializable]
    public class BuildingLevelData
    {
        public int level = 1;
        public float upgradeTimeSeconds = 60f;
        public List<ResourceAmount> upgradeCost = new List<ResourceAmount>();

        [Header("Applies when the building's category matches")]
        public double productionPerHour;
        public long storageCapacityBonus;
        public float defenseBonusPercent;
        public int hospitalCapacity;
        public int builderSlotsUnlocked;
    }
}
