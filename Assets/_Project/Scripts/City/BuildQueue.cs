using System;
using System.Collections.Generic;
using LegacyOfWar.Core;

namespace LegacyOfWar.City
{
    [Serializable]
    public class BuildQueueEntry
    {
        public int slotIndex;
        public int targetLevel;
        public long endUtcTicks;

        public BuildQueueEntry()
        {
        }

        public BuildQueueEntry(int slotIndex, int targetLevel, long endUtcTicks)
        {
            this.slotIndex = slotIndex;
            this.targetLevel = targetLevel;
            this.endUtcTicks = endUtcTicks;
        }
    }

    public class BuildQueue
    {
        private readonly List<BuildQueueEntry> _active = new List<BuildQueueEntry>();

        public int BuilderSlotsOwned { get; set; } = 1;

        public IReadOnlyList<BuildQueueEntry> ActiveEntries => _active;

        public bool HasFreeBuilder()
        {
            return _active.Count < BuilderSlotsOwned;
        }

        public bool IsSlotUpgrading(int slotIndex)
        {
            for (var i = 0; i < _active.Count; i++)
            {
                if (_active[i].slotIndex == slotIndex)
                {
                    return true;
                }
            }
            return false;
        }

        public void Enqueue(BuildQueueEntry entry)
        {
            _active.Add(entry);
        }

        public List<BuildQueueEntry> PollCompleted()
        {
            var completed = new List<BuildQueueEntry>();
            for (var i = _active.Count - 1; i >= 0; i--)
            {
                if (GameClock.HasPassed(_active[i].endUtcTicks))
                {
                    completed.Add(_active[i]);
                    _active.RemoveAt(i);
                }
            }
            return completed;
        }

        public bool TryInstantComplete(int slotIndex)
        {
            for (var i = 0; i < _active.Count; i++)
            {
                if (_active[i].slotIndex == slotIndex)
                {
                    _active[i].endUtcTicks = GameClock.UtcNowTicks;
                    return true;
                }
            }
            return false;
        }

        public void Clear()
        {
            _active.Clear();
        }
    }
}
