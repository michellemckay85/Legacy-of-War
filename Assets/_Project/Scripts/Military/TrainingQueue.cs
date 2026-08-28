using System;
using System.Collections.Generic;
using LegacyOfWar.Core;

namespace LegacyOfWar.Military
{
    [Serializable]
    public class TrainingQueueEntry
    {
        public TroopType type;
        public int tier;
        public long count;
        public long endUtcTicks;
    }

    public class TrainingQueue
    {
        private static readonly List<TrainingQueueEntry> Empty = new List<TrainingQueueEntry>();
        private readonly Dictionary<TroopType, List<TrainingQueueEntry>> _queues = new Dictionary<TroopType, List<TrainingQueueEntry>>();

        public long GetQueueReadyUtcTicks(TroopType type)
        {
            if (_queues.TryGetValue(type, out var list) && list.Count > 0)
            {
                return list[list.Count - 1].endUtcTicks;
            }
            return GameClock.UtcNowTicks;
        }

        public void Enqueue(TroopType type, TrainingQueueEntry entry)
        {
            if (!_queues.TryGetValue(type, out var list))
            {
                list = new List<TrainingQueueEntry>();
                _queues[type] = list;
            }
            list.Add(entry);
        }

        public IReadOnlyList<TrainingQueueEntry> GetQueue(TroopType type)
        {
            return _queues.TryGetValue(type, out var list) ? list : Empty;
        }

        public List<TrainingQueueEntry> PollCompleted()
        {
            var completed = new List<TrainingQueueEntry>();
            foreach (var list in _queues.Values)
            {
                while (list.Count > 0 && GameClock.HasPassed(list[0].endUtcTicks))
                {
                    completed.Add(list[0]);
                    list.RemoveAt(0);
                }
            }
            return completed;
        }

        public List<TrainingQueueEntry> CaptureState()
        {
            var all = new List<TrainingQueueEntry>();
            foreach (var list in _queues.Values)
            {
                all.AddRange(list);
            }
            return all;
        }

        public void RestoreState(List<TrainingQueueEntry> entries)
        {
            _queues.Clear();
            if (entries == null)
            {
                return;
            }

            foreach (var entry in entries)
            {
                Enqueue(entry.type, entry);
            }
        }
    }
}
