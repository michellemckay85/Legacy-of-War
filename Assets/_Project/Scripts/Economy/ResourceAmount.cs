using System;

namespace LegacyOfWar.Economy
{
    [Serializable]
    public class ResourceAmount
    {
        public ResourceType type;
        public long amount;

        public ResourceAmount()
        {
        }

        public ResourceAmount(ResourceType type, long amount)
        {
            this.type = type;
            this.amount = amount;
        }
    }
}
