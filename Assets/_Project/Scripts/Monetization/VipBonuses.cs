namespace LegacyOfWar.Monetization
{
    /// <summary>
    /// Gameplay multipliers derived from VIP level / monthly subscription.
    /// Kept as pure functions so economy, city, and military systems stay free
    /// of IAP package dependencies beyond reading IAPManager.Instance.
    /// </summary>
    public static class VipBonuses
    {
        private const float ProductionPerVipLevel = 0.02f;
        private const float MonthlyProductionBonus = 0.10f;
        private const float MonthlyTimerBonus = 0.10f;

        public static float ProductionMultiplier(VIPSystem vip)
        {
            if (vip == null)
            {
                return 1f;
            }

            var multiplier = 1f + vip.VipLevel * ProductionPerVipLevel;
            if (vip.VipMonthlyActive)
            {
                multiplier += MonthlyProductionBonus;
            }
            return multiplier;
        }

        /// <summary>
        /// Multiplier applied to build / train / march durations. Values below 1
        /// mean faster completion (e.g. 0.9 = 10% shorter timers).
        /// </summary>
        public static float TimerMultiplier(VIPSystem vip)
        {
            if (vip == null || !vip.VipMonthlyActive)
            {
                return 1f;
            }

            return 1f - MonthlyTimerBonus;
        }

        public static VIPSystem CurrentVip()
        {
            return IAPManager.Instance != null ? IAPManager.Instance.Vip : null;
        }
    }
}
