namespace LegacyOfWar.Monetization
{
    public class VIPSystem
    {
        private static readonly long[] LevelThresholds = { 0, 100, 300, 600, 1000, 2000, 3500, 5500, 8000, 12000, 18000 };

        public long VipPoints { get; private set; }
        public bool VipMonthlyActive { get; set; }
        public long VipMonthlyExpiresUtcTicks { get; set; }

        public int VipLevel
        {
            get
            {
                var level = 0;
                for (var i = 0; i < LevelThresholds.Length; i++)
                {
                    if (VipPoints >= LevelThresholds[i])
                    {
                        level = i;
                    }
                }
                return level;
            }
        }

        public void AddPoints(long points)
        {
            if (points > 0)
            {
                VipPoints += points;
            }
        }

        public void SetPoints(long points)
        {
            VipPoints = points < 0 ? 0 : points;
        }
    }
}
