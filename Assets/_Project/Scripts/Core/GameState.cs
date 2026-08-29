using System;
using LegacyOfWar.Alliance;
using LegacyOfWar.City;
using LegacyOfWar.Economy;
using LegacyOfWar.Military;
using LegacyOfWar.Monetization;
using LegacyOfWar.WorldMap;

namespace LegacyOfWar.Core
{
    [Serializable]
    public class GameState
    {
        public long lastSaveUtcTicks;
        public CitySaveData city = new CitySaveData();
        public ResourceSaveData resources = new ResourceSaveData();
        public MilitarySaveData military = new MilitarySaveData();
        public WorldMapSaveData worldMap = new WorldMapSaveData();
        public AllianceSaveData alliance = new AllianceSaveData();
        public MonetizationSaveData monetization = new MonetizationSaveData();
    }
}
