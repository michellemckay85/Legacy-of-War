using System.Collections.Generic;
using LegacyOfWar.City;
using LegacyOfWar.Military;
using LegacyOfWar.Monetization;
using LegacyOfWar.WorldMap;
using UnityEngine;

namespace LegacyOfWar.Core
{
    /// <summary>
    /// Convenience entry points for wiring buttons / debug tools without map UI.
    /// Attach to any boot-scene GameObject (optional).
    /// </summary>
    public class GameplayCommands : MonoBehaviour
    {
        public bool TryUpgrade(int slotIndex)
        {
            return CityGrid.Instance != null && CityGrid.Instance.TryStartUpgrade(slotIndex);
        }

        public bool TryTrain(TroopType type, int tier, int count)
        {
            return TroopManager.Instance != null && TroopManager.Instance.TryQueueTraining(type, tier, count);
        }

        public bool TryGatherWithHomeArmy(long infantryCount = 100)
        {
            return TryMarch(MarchType.Gather, infantryCount);
        }

        public bool TryAttackNearestWilds(long infantryCount = 100)
        {
            return TryMarch(MarchType.Attack, infantryCount);
        }

        public bool TrySpeedupBuilding(int slotIndex)
        {
            return SpeedupService.TrySpeedupBuilding(slotIndex);
        }

        public bool TrySpeedupTraining(TroopType type)
        {
            return SpeedupService.TrySpeedupTraining(type);
        }

        public bool TrySpeedupMarch(int marchIndex)
        {
            return SpeedupService.TrySpeedupMarch(marchIndex);
        }

        private static bool TryMarch(MarchType type, long infantryCount)
        {
            if (MarchController.Instance == null || TroopManager.Instance == null)
            {
                return false;
            }

            var available = TroopManager.Instance.HomeArmy.GetCount(TroopType.Infantry, 1);
            var send = System.Math.Min(infantryCount, available);
            if (send <= 0)
            {
                return false;
            }

            return MarchController.Instance.TryMarchToNearest(
                type,
                new List<TroopStack> { new TroopStack(TroopType.Infantry, 1, send) });
        }
    }
}
