using System;
using System.Collections.Generic;

namespace LegacyOfWar.Military
{
    [Serializable]
    public class MilitarySaveData
    {
        public List<TroopStack> homeArmy = new List<TroopStack>();
        public List<TrainingQueueEntry> trainingQueue = new List<TrainingQueueEntry>();
    }
}
