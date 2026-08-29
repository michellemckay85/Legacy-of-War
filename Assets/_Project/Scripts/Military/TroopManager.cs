using System;
using System.Collections.Generic;
using LegacyOfWar.City;
using LegacyOfWar.Core;
using LegacyOfWar.Economy;
using LegacyOfWar.Monetization;
using UnityEngine;

namespace LegacyOfWar.Military
{
    public class TroopManager : Singleton<TroopManager>
    {
        [SerializeField] private TroopCatalog troopCatalog;

        public TroopCatalog Catalog => troopCatalog;
        public Army HomeArmy { get; private set; } = new Army();
        public TrainingQueue Queue { get; private set; } = new TrainingQueue();

        public void EnsureRuntimeData()
        {
            if (troopCatalog == null || troopCatalog.definitions == null || troopCatalog.definitions.Count == 0)
            {
                troopCatalog = DefaultGameData.CreateTroopCatalog();
            }
        }

        public void InitializeDefaults()
        {
            EnsureRuntimeData();
            HomeArmy = new Army();
            Queue = new TrainingQueue();
        }

        public bool TryQueueTraining(TroopType type, int tier, int count)
        {
            EnsureRuntimeData();
            if (count <= 0 || troopCatalog == null)
            {
                return false;
            }

            var definition = troopCatalog.Get(type);
            var tierData = definition != null ? definition.GetTier(tier) : null;
            if (tierData == null)
            {
                return false;
            }

            var trainingBuilding = FindBuildingOfType(tierData.requiredBuilding);
            if (trainingBuilding == null || trainingBuilding.level < tierData.requiredBuildingLevel)
            {
                return false;
            }

            var totalCost = MultiplyCost(tierData.trainCostPerUnit, count);
            if (ResourceManager.Instance == null || !ResourceManager.Instance.TrySpend(totalCost))
            {
                return false;
            }

            var startTicks = Queue.GetQueueReadyUtcTicks(type);
            var durationSeconds = (double)tierData.trainTimeSecondsPerUnit * count
                                  * VipBonuses.TimerMultiplier(VipBonuses.CurrentVip());
            var endTicks = startTicks + (long)(durationSeconds * TimeSpan.TicksPerSecond);

            Queue.Enqueue(type, new TrainingQueueEntry
            {
                type = type,
                tier = tier,
                count = count,
                endUtcTicks = endTicks
            });

            EventBus.Publish(new TroopsQueuedEvent(type, tier, count));
            return true;
        }

        private BuildingInstance FindBuildingOfType(BuildingType type)
        {
            if (CityGrid.Instance == null)
            {
                return null;
            }

            foreach (var building in CityGrid.Instance.Buildings)
            {
                if (building.type == type && building.IsBuilt)
                {
                    return building;
                }
            }
            return null;
        }

        private static List<ResourceAmount> MultiplyCost(List<ResourceAmount> perUnit, int count)
        {
            var result = new List<ResourceAmount>();
            foreach (var cost in perUnit)
            {
                result.Add(new ResourceAmount(cost.type, cost.amount * count));
            }
            return result;
        }

        private void Update()
        {
            ProcessCompletedTraining();
        }

        public void ProcessCompletedTraining()
        {
            var completed = Queue.PollCompleted();
            foreach (var entry in completed)
            {
                HomeArmy.Add(entry.type, entry.tier, entry.count);
                EventBus.Publish(new TroopsTrainedEvent(entry.type, entry.tier, entry.count));
            }
        }

        public MilitarySaveData CaptureState()
        {
            return new MilitarySaveData
            {
                homeArmy = HomeArmy.CaptureState(),
                trainingQueue = Queue.CaptureState()
            };
        }

        public void RestoreState(MilitarySaveData data)
        {
            InitializeDefaults();
            if (data == null)
            {
                return;
            }

            HomeArmy.RestoreState(data.homeArmy);
            Queue.RestoreState(data.trainingQueue);
        }
    }
}
