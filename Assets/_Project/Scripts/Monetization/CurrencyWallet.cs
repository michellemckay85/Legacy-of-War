using System;
using LegacyOfWar.Core;

namespace LegacyOfWar.Monetization
{
    public class CurrencyWallet
    {
        public long Gems { get; private set; }

        public void Set(long amount)
        {
            Gems = Math.Max(0, amount);
            EventBus.Publish(new GemsChangedEvent(Gems));
        }

        public void Add(long amount)
        {
            if (amount <= 0)
            {
                return;
            }

            Gems += amount;
            EventBus.Publish(new GemsChangedEvent(Gems));
        }

        public bool TrySpend(long amount)
        {
            if (amount <= 0 || Gems < amount)
            {
                return false;
            }

            Gems -= amount;
            EventBus.Publish(new GemsChangedEvent(Gems));
            return true;
        }
    }
}
