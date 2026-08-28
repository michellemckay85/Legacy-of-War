using System;

namespace LegacyOfWar.Monetization
{
    [Serializable]
    public class MonetizationSaveData
    {
        public long gems;
        public long vipPoints;
        public bool vipMonthlyActive;
        public long vipMonthlyExpiresUtcTicks;
    }
}
