using System.Collections.Generic;

namespace LegacyOfWar.Military
{
    public class Army
    {
        private readonly List<TroopStack> _stacks = new List<TroopStack>();

        public IReadOnlyList<TroopStack> Stacks => _stacks;

        public bool IsEmpty
        {
            get
            {
                foreach (var stack in _stacks)
                {
                    if (stack.count > 0)
                    {
                        return false;
                    }
                }
                return true;
            }
        }

        public long GetCount(TroopType type, int tier)
        {
            var stack = Find(type, tier);
            return stack?.count ?? 0;
        }

        public void Add(TroopType type, int tier, long count)
        {
            if (count <= 0)
            {
                return;
            }

            var stack = Find(type, tier);
            if (stack != null)
            {
                stack.count += count;
            }
            else
            {
                _stacks.Add(new TroopStack(type, tier, count));
            }
        }

        public bool TryRemove(TroopType type, int tier, long count)
        {
            var stack = Find(type, tier);
            if (stack == null || stack.count < count)
            {
                return false;
            }

            stack.count -= count;
            if (stack.count == 0)
            {
                _stacks.Remove(stack);
            }
            return true;
        }

        public double TotalPower(TroopCatalog catalog, bool useAttack)
        {
            double total = 0;
            foreach (var stack in _stacks)
            {
                var definition = catalog != null ? catalog.Get(stack.type) : null;
                var tierData = definition != null ? definition.GetTier(stack.tier) : null;
                if (tierData == null)
                {
                    continue;
                }

                total += stack.count * (useAttack ? tierData.attack : tierData.defense);
            }
            return total;
        }

        public long TotalLoad(TroopCatalog catalog)
        {
            long total = 0;
            foreach (var stack in _stacks)
            {
                var definition = catalog != null ? catalog.Get(stack.type) : null;
                var tierData = definition != null ? definition.GetTier(stack.tier) : null;
                if (tierData != null)
                {
                    total += stack.count * tierData.loadCapacity;
                }
            }
            return total;
        }

        public List<TroopStack> CaptureState()
        {
            return new List<TroopStack>(_stacks);
        }

        public void RestoreState(List<TroopStack> stacks)
        {
            _stacks.Clear();
            if (stacks == null)
            {
                return;
            }

            foreach (var stack in stacks)
            {
                if (stack.count > 0)
                {
                    _stacks.Add(new TroopStack(stack.type, stack.tier, stack.count));
                }
            }
        }

        private TroopStack Find(TroopType type, int tier)
        {
            foreach (var stack in _stacks)
            {
                if (stack.type == type && stack.tier == tier)
                {
                    return stack;
                }
            }
            return null;
        }
    }
}
