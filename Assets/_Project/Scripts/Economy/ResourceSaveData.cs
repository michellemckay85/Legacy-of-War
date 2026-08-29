using System;
using System.Collections.Generic;

namespace LegacyOfWar.Economy
{
    [Serializable]
    public class ResourceSaveData
    {
        public List<ResourceAmount> amounts = new List<ResourceAmount>();
    }
}
