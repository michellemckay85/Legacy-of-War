using System;
using System.Collections.Generic;

namespace LegacyOfWar.Economy
{
    public class ResourceWallet
    {
        private readonly Dictionary<ResourceType, long> _amounts = new Dictionary<ResourceType, long>();
        private readonly Dictionary<ResourceType, long> _capacities = new Dictionary<ResourceType, long>();

        public long Get(ResourceType type)
        {
            return _amounts.TryGetValue(type, out var value) ? value : 0;
        }

        public long GetCapacity(ResourceType type)
        {
            return _capacities.TryGetValue(type, out var value) ? value : long.MaxValue;
        }

        public void SetCapacity(ResourceType type, long capacity)
        {
            _capacities[type] = Math.Max(0, capacity);
            if (Get(type) > _capacities[type])
            {
                _amounts[type] = _capacities[type];
            }
        }

        public void Set(ResourceType type, long amount)
        {
            _amounts[type] = Math.Max(0, Math.Min(amount, GetCapacity(type)));
        }

        public long Add(ResourceType type, long amount)
        {
            if (amount == 0)
            {
                return Get(type);
            }

            var newValue = Get(type) + amount;
            newValue = Math.Max(0, Math.Min(newValue, GetCapacity(type)));
            _amounts[type] = newValue;
            return newValue;
        }

        public bool CanAfford(IEnumerable<ResourceAmount> costs)
        {
            foreach (var cost in costs)
            {
                if (Get(cost.type) < cost.amount)
                {
                    return false;
                }
            }
            return true;
        }

        public bool TrySpend(IEnumerable<ResourceAmount> costs)
        {
            var costList = new List<ResourceAmount>(costs);
            if (!CanAfford(costList))
            {
                return false;
            }

            foreach (var cost in costList)
            {
                Add(cost.type, -cost.amount);
            }
            return true;
        }
    }
}
