using System;
using System.Collections.Generic;
using LegacyOfWar.Economy;
using LegacyOfWar.Military;

namespace LegacyOfWar.WorldMap
{
    [Serializable]
    public class March
    {
        public MarchType marchType;
        public int targetX;
        public int targetY;
        public List<TroopStack> outboundArmy = new List<TroopStack>();
        public long departUtcTicks;
        public long arriveUtcTicks;
        public long returnUtcTicks;
        public bool resolved;

        public bool won;
        public ResourceType rewardResourceType;
        public long rewardAmount;
        public List<TroopStack> survivors = new List<TroopStack>();
    }

    [Serializable]
    public class PendingReturn
    {
        public long readyUtcTicks;
        public List<TroopStack> stacks = new List<TroopStack>();
    }

    [Serializable]
    public class WorldTileDelta
    {
        public int x;
        public int y;
        public bool removed;
        public long resourceAmount;
    }

    [Serializable]
    public class WorldMapSaveData
    {
        public List<March> activeMarches = new List<March>();
        public List<PendingReturn> pendingReturns = new List<PendingReturn>();
        public List<WorldTileDelta> tileDeltas = new List<WorldTileDelta>();
    }
}
