using System;

namespace LegacyOfWar.Core
{
    public static class GameClock
    {
        public static DateTime UtcNow => DateTime.UtcNow;

        public static long UtcNowTicks => DateTime.UtcNow.Ticks;

        public static double ElapsedSecondsSince(long utcTicks)
        {
            if (utcTicks <= 0)
            {
                return 0;
            }

            var elapsed = new TimeSpan(DateTime.UtcNow.Ticks - utcTicks);
            return Math.Max(0, elapsed.TotalSeconds);
        }

        public static bool HasPassed(long targetUtcTicks)
        {
            return targetUtcTicks > 0 && DateTime.UtcNow.Ticks >= targetUtcTicks;
        }

        public static long SecondsFromNow(double seconds)
        {
            return DateTime.UtcNow.AddSeconds(seconds).Ticks;
        }
    }
}
