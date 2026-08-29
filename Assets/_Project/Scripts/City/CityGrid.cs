using System.Collections.Generic;
using LegacyOfWar.Core;
using LegacyOfWar.Economy;
using LegacyOfWar.Monetization;
using UnityEngine;

namespace LegacyOfWar.City
{
    /// <summary>
    /// Slot order here must match the layout the UI presents, since save data
    /// and the build menu both address buildings by slot index.
    /// </summary>
    public class CityGrid : Singleton<CityGrid>
    {
        [SerializeField] private BuildingCatalog buildingCatalog;
        [SerializeField] private List<BuildingType> slotLayout = new List<BuildingType>();

        private readonly List<BuildingInstance> _buildings = new List<BuildingInstance>();
        public BuildQueue Queue { get; private set; } = new BuildQueue();

        public IReadOnlyList<BuildingInstance> Buildings => _buildings;
        public BuildingCatalog Catalog => buildingCatalog;

        public void EnsureRuntimeData()
        {
            if (buildingCatalog == null || buildingCatalog.definitions == null || buildingCatalog.definitions.Count == 0)
            {
                buildingCatalog = DefaultGameData.CreateBuildingCatalog();
            }

            if (slotLayout == null || slotLayout.Count == 0)
            {
                slotLayout = new List<BuildingType>(DefaultGameData.DefaultSlotLayout);
            }
        }

        public void InitializeDefaults()
        {
            EnsureRuntimeData();
            _buildings.Clear();
            Queue = new BuildQueue { BuilderSlotsOwned = 1 };
            for (var i = 0; i < slotLayout.Count; i++)
            {
                var startLevel = slotLayout[i] == BuildingType.Capitol ? 1 : 0;
                _buildings.Add(new BuildingInstance(slotLayout[i], i, startLevel));
            }
            SyncBuilderSlotsFromCapitol();
        }

        public BuildingInstance GetBuilding(int slotIndex)
        {
            return slotIndex >= 0 && slotIndex < _buildings.Count ? _buildings[slotIndex] : null;
        }

        public BuildingDefinition GetDefinition(BuildingType type)
        {
            EnsureRuntimeData();
            return buildingCatalog != null ? buildingCatalog.Get(type) : null;
        }

        public int GetCapitolLevel()
        {
            foreach (var building in _buildings)
            {
                if (building.type == BuildingType.Capitol)
                {
                    return building.level;
                }
            }
            return 0;
        }

        public int GetBuilderSlotsOwned() => Queue.BuilderSlotsOwned;

        public void AddBuilderSlot(int amount = 1)
        {
            Queue.BuilderSlotsOwned += amount;
        }

        public void SyncBuilderSlotsFromCapitol()
        {
            var capitolLevel = GetCapitolLevel();
            if (capitolLevel <= 0)
            {
                Queue.BuilderSlotsOwned = Mathf.Max(1, Queue.BuilderSlotsOwned);
                return;
            }

            var definition = GetDefinition(BuildingType.Capitol);
            var levelData = definition != null ? definition.GetLevelData(capitolLevel) : null;
            var unlocked = levelData != null && levelData.builderSlotsUnlocked > 0
                ? levelData.builderSlotsUnlocked
                : 1;
            Queue.BuilderSlotsOwned = Mathf.Max(Queue.BuilderSlotsOwned, unlocked);
        }

        public bool TryStartUpgrade(int slotIndex)
        {
            EnsureRuntimeData();
            var building = GetBuilding(slotIndex);
            if (building == null || Queue.IsSlotUpgrading(slotIndex) || !Queue.HasFreeBuilder())
            {
                return false;
            }

            var definition = GetDefinition(building.type);
            var nextLevel = building.level + 1;
            var levelData = definition != null ? definition.GetLevelData(nextLevel) : null;
            if (levelData == null)
            {
                return false;
            }

            // Genre rule: non-Capitol buildings cannot exceed Capitol level.
            if (building.type != BuildingType.Capitol && nextLevel > GetCapitolLevel())
            {
                return false;
            }

            if (ResourceManager.Instance == null || !ResourceManager.Instance.TrySpend(levelData.upgradeCost))
            {
                return false;
            }

            var duration = levelData.upgradeTimeSeconds * VipBonuses.TimerMultiplier(VipBonuses.CurrentVip());
            var endTime = GameClock.SecondsFromNow(duration);
            Queue.Enqueue(new BuildQueueEntry(slotIndex, nextLevel, endTime));
            EventBus.Publish(new BuildingUpgradeStartedEvent(slotIndex, nextLevel));
            return true;
        }

        public long GetTotalStorageBonus()
        {
            return (long)SumLevelField(data => data.storageCapacityBonus);
        }

        public int GetTotalHospitalCapacity()
        {
            return (int)SumLevelField(data => data.hospitalCapacity);
        }

        public float GetTotalWallDefenseBonusPercent()
        {
            return (float)SumLevelField(data => data.defenseBonusPercent);
        }

        private double SumLevelField(System.Func<BuildingLevelData, double> selector)
        {
            double total = 0;
            foreach (var building in _buildings)
            {
                if (!building.IsBuilt)
                {
                    continue;
                }

                var definition = GetDefinition(building.type);
                var levelData = definition != null ? definition.GetLevelData(building.level) : null;
                if (levelData != null)
                {
                    total += selector(levelData);
                }
            }
            return total;
        }

        private void Update()
        {
            ProcessCompletedUpgrades();
        }

        /// <summary>
        /// Applies any upgrades whose timer has already elapsed. Called once from
        /// GameManager right after RestoreState, before offline production is
        /// calculated, so a building that finished upgrading while the app was
        /// closed contributes its new level for the right portion of that gap.
        /// </summary>
        public void ProcessCompletedUpgrades()
        {
            var completed = Queue.PollCompleted();
            foreach (var entry in completed)
            {
                var building = GetBuilding(entry.slotIndex);
                if (building == null)
                {
                    continue;
                }

                building.level = entry.targetLevel;
                if (building.type == BuildingType.Capitol)
                {
                    SyncBuilderSlotsFromCapitol();
                }
                EventBus.Publish(new BuildingUpgradeCompletedEvent(entry.slotIndex, entry.targetLevel));
            }
        }

        public CitySaveData CaptureState()
        {
            var data = new CitySaveData { builderSlotsOwned = Queue.BuilderSlotsOwned };
            foreach (var building in _buildings)
            {
                data.buildings.Add(new BuildingSaveEntry
                {
                    slotIndex = building.slotIndex,
                    buildingType = building.type,
                    level = building.level
                });
            }
            data.activeUpgrades.AddRange(Queue.ActiveEntries);
            return data;
        }

        public void RestoreState(CitySaveData data)
        {
            InitializeDefaults();
            if (data == null)
            {
                return;
            }

            foreach (var saved in data.buildings)
            {
                var building = ResolveSavedBuilding(saved);
                if (building != null)
                {
                    building.level = saved.level;
                }
            }

            Queue.BuilderSlotsOwned = Mathf.Max(1, data.builderSlotsOwned);
            SyncBuilderSlotsFromCapitol();
            foreach (var entry in data.activeUpgrades)
            {
                Queue.Enqueue(entry);
            }
        }

        private BuildingInstance ResolveSavedBuilding(BuildingSaveEntry saved)
        {
            // Slot index is primary so older saves (without buildingType) still load.
            // Fall back to type when the layout changed and the slot no longer exists.
            var bySlot = GetBuilding(saved.slotIndex);
            if (bySlot != null)
            {
                return bySlot;
            }

            foreach (var building in _buildings)
            {
                if (building.type == saved.buildingType)
                {
                    return building;
                }
            }

            return null;
        }
    }
}
