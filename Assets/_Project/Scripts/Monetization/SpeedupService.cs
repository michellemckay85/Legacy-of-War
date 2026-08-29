using System;
using LegacyOfWar.City;
using LegacyOfWar.Core;
using LegacyOfWar.Military;
using LegacyOfWar.WorldMap;
using UnityEngine;

namespace LegacyOfWar.Monetization
{
    /// <summary>
    /// Gem sinks for finishing (or shaving) build / training / march timers.
    /// Cost is 1 gem per remaining minute, rounded up, minimum 1.
    /// </summary>
    public static class SpeedupService
    {
        public static long GemCostForRemainingSeconds(double remainingSeconds)
        {
            if (remainingSeconds <= 0)
            {
                return 0;
            }

            return Math.Max(1, (long)Math.Ceiling(remainingSeconds / 60.0));
        }

        public static long PreviewBuildingSpeedupCost(int slotIndex)
        {
            var entry = FindBuildingEntry(slotIndex);
            return entry == null ? 0 : GemCostForRemainingSeconds(RemainingSeconds(entry.endUtcTicks));
        }

        public static bool TrySpeedupBuilding(int slotIndex)
        {
            var entry = FindBuildingEntry(slotIndex);
            if (entry == null || IAPManager.Instance == null)
            {
                return false;
            }

            var cost = GemCostForRemainingSeconds(RemainingSeconds(entry.endUtcTicks));
            if (cost <= 0)
            {
                return CityGrid.Instance.Queue.TryInstantComplete(slotIndex);
            }

            if (!IAPManager.Instance.SpendGems(cost))
            {
                return false;
            }

            CityGrid.Instance.Queue.TryInstantComplete(slotIndex);
            CityGrid.Instance.ProcessCompletedUpgrades();
            return true;
        }

        public static long PreviewTrainingSpeedupCost(TroopType type)
        {
            var entry = FindTrainingHead(type);
            return entry == null ? 0 : GemCostForRemainingSeconds(RemainingSeconds(entry.endUtcTicks));
        }

        public static bool TrySpeedupTraining(TroopType type)
        {
            var entry = FindTrainingHead(type);
            if (entry == null || IAPManager.Instance == null || TroopManager.Instance == null)
            {
                return false;
            }

            var cost = GemCostForRemainingSeconds(RemainingSeconds(entry.endUtcTicks));
            if (cost > 0 && !IAPManager.Instance.SpendGems(cost))
            {
                return false;
            }

            entry.endUtcTicks = GameClock.UtcNowTicks;
            TroopManager.Instance.ProcessCompletedTraining();
            return true;
        }

        public static long PreviewMarchSpeedupCost(int marchIndex)
        {
            var march = FindMarch(marchIndex);
            if (march == null)
            {
                return 0;
            }

            var targetTicks = march.resolved ? march.returnUtcTicks : march.arriveUtcTicks;
            return GemCostForRemainingSeconds(RemainingSeconds(targetTicks));
        }

        public static bool TrySpeedupMarch(int marchIndex)
        {
            var march = FindMarch(marchIndex);
            if (march == null || IAPManager.Instance == null || MarchController.Instance == null)
            {
                return false;
            }

            var targetTicks = march.resolved ? march.returnUtcTicks : march.arriveUtcTicks;
            var cost = GemCostForRemainingSeconds(RemainingSeconds(targetTicks));
            if (cost > 0 && !IAPManager.Instance.SpendGems(cost))
            {
                return false;
            }

            if (march.resolved)
            {
                march.returnUtcTicks = GameClock.UtcNowTicks;
            }
            else
            {
                march.arriveUtcTicks = GameClock.UtcNowTicks;
            }

            MarchController.Instance.ProcessCompletedMarches();
            return true;
        }

        private static double RemainingSeconds(long endUtcTicks)
        {
            if (endUtcTicks <= 0 || GameClock.HasPassed(endUtcTicks))
            {
                return 0;
            }

            return (endUtcTicks - GameClock.UtcNowTicks) / (double)TimeSpan.TicksPerSecond;
        }

        private static BuildQueueEntry FindBuildingEntry(int slotIndex)
        {
            if (CityGrid.Instance == null)
            {
                return null;
            }

            foreach (var entry in CityGrid.Instance.Queue.ActiveEntries)
            {
                if (entry.slotIndex == slotIndex)
                {
                    return entry;
                }
            }
            return null;
        }

        private static TrainingQueueEntry FindTrainingHead(TroopType type)
        {
            if (TroopManager.Instance == null)
            {
                return null;
            }

            var queue = TroopManager.Instance.Queue.GetQueue(type);
            return queue.Count > 0 ? queue[0] : null;
        }

        private static March FindMarch(int marchIndex)
        {
            if (MarchController.Instance == null)
            {
                return null;
            }

            var marches = MarchController.Instance.ActiveMarches;
            if (marchIndex < 0 || marchIndex >= marches.Count)
            {
                return null;
            }

            return marches[marchIndex];
        }
    }
}
