using System.Collections.Generic;
using LegacyOfWar.City;
using LegacyOfWar.Core;
using UnityEngine;

namespace LegacyOfWar.Economy
{
    public class ResourceManager : Singleton<ResourceManager>
    {
        private const long BaseCapacityPerResource = 5000;
        private const float TickIntervalSeconds = 1f;

        private readonly ResourceWallet _wallet = new ResourceWallet();
        private readonly Dictionary<ResourceType, double> _fractionalAccumulator = new Dictionary<ResourceType, double>();
        private float _tickTimer;

        private void OnEnable()
        {
            EventBus.Subscribe<BuildingUpgradeCompletedEvent>(OnBuildingUpgraded);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<BuildingUpgradeCompletedEvent>(OnBuildingUpgraded);
        }

        private void OnBuildingUpgraded(BuildingUpgradeCompletedEvent evt)
        {
            RefreshCapacities();
        }

        public void InitializeDefaults()
        {
            _wallet.Set(ResourceType.Food, 1000);
            _wallet.Set(ResourceType.Lumber, 1000);
            _wallet.Set(ResourceType.Ore, 1000);
            _wallet.Set(ResourceType.Gold, 500);
            RefreshCapacities();
            PublishAllResourceEvents();
        }

        public void RefreshCapacities()
        {
            var bonus = CityGrid.Instance != null ? CityGrid.Instance.GetTotalStorageBonus() : 0;
            foreach (ResourceType type in System.Enum.GetValues(typeof(ResourceType)))
            {
                _wallet.SetCapacity(type, BaseCapacityPerResource + bonus);
            }
        }

        public long GetAmount(ResourceType type) => _wallet.Get(type);

        public long GetCapacity(ResourceType type) => _wallet.GetCapacity(type);

        public long GetFreeCapacity(ResourceType type) => System.Math.Max(0, GetCapacity(type) - GetAmount(type));

        public bool CanAfford(IEnumerable<ResourceAmount> costs) => _wallet.CanAfford(costs);

        public bool TrySpend(IEnumerable<ResourceAmount> costs)
        {
            var costList = costs as IList<ResourceAmount> ?? new List<ResourceAmount>(costs);
            if (!_wallet.TrySpend(costList))
            {
                return false;
            }

            foreach (var cost in costList)
            {
                EventBus.Publish(new ResourcesChangedEvent(cost.type, _wallet.Get(cost.type)));
            }
            return true;
        }

        public void Add(ResourceType type, long amount)
        {
            var newAmount = _wallet.Add(type, amount);
            EventBus.Publish(new ResourcesChangedEvent(type, newAmount));
        }

        /// <summary>
        /// Adds up to <paramref name="amount"/> without exceeding capacity.
        /// Returns how many units were actually stored.
        /// </summary>
        public long TryAddUpTo(ResourceType type, long amount)
        {
            if (amount <= 0)
            {
                return 0;
            }

            var accepted = System.Math.Min(amount, GetFreeCapacity(type));
            if (accepted > 0)
            {
                Add(type, accepted);
            }
            return accepted;
        }

        private void Update()
        {
            _tickTimer += Time.deltaTime;
            while (_tickTimer >= TickIntervalSeconds)
            {
                _tickTimer -= TickIntervalSeconds;
                ApplyProductionTick(TickIntervalSeconds);
            }
        }

        private void ApplyProductionTick(float seconds)
        {
            if (CityGrid.Instance == null)
            {
                return;
            }

            var ratesPerHour = ProductionCalculator.CalculateRatesPerHour(CityGrid.Instance);
            foreach (var pair in ratesPerHour)
            {
                AccumulateFraction(pair.Key, pair.Value / 3600.0 * seconds);
            }
        }

        private void AccumulateFraction(ResourceType type, double amount)
        {
            if (!_fractionalAccumulator.TryGetValue(type, out var current))
            {
                current = 0;
            }

            current += amount;
            var whole = (long)current;
            if (whole > 0)
            {
                current -= whole;
                Add(type, whole);
            }

            _fractionalAccumulator[type] = current;
        }

        public void ApplyOfflineProduction(double elapsedSeconds)
        {
            if (elapsedSeconds <= 0 || CityGrid.Instance == null)
            {
                return;
            }

            var ratesPerHour = ProductionCalculator.CalculateRatesPerHour(CityGrid.Instance);
            foreach (var pair in ratesPerHour)
            {
                var gained = (long)(pair.Value / 3600.0 * elapsedSeconds);
                if (gained > 0)
                {
                    Add(pair.Key, gained);
                }
            }
        }

        public ResourceSaveData CaptureState()
        {
            var data = new ResourceSaveData();
            foreach (ResourceType type in System.Enum.GetValues(typeof(ResourceType)))
            {
                data.amounts.Add(new ResourceAmount(type, _wallet.Get(type)));
            }
            return data;
        }

        public void RestoreState(ResourceSaveData data)
        {
            InitializeDefaults();
            if (data == null)
            {
                return;
            }

            foreach (var entry in data.amounts)
            {
                _wallet.Set(entry.type, entry.amount);
            }

            RefreshCapacities();
            PublishAllResourceEvents();
        }

        private void PublishAllResourceEvents()
        {
            foreach (ResourceType type in System.Enum.GetValues(typeof(ResourceType)))
            {
                EventBus.Publish(new ResourcesChangedEvent(type, _wallet.Get(type)));
            }
        }
    }
}
