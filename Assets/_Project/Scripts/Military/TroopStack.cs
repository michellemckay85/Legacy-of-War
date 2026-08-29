using System;

namespace LegacyOfWar.Military
{
    [Serializable]
    public class TroopStack
    {
        public TroopType type;
        public int tier;
        public long count;

        public TroopStack()
        {
        }

        public TroopStack(TroopType type, int tier, long count)
        {
            this.type = type;
            this.tier = tier;
            this.count = count;
        }
    }
}
