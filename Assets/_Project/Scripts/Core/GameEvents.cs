using LegacyOfWar.Economy;
using LegacyOfWar.Military;

namespace LegacyOfWar.Core
{
    public readonly struct ResourcesChangedEvent
    {
        public readonly ResourceType Type;
        public readonly long NewAmount;

        public ResourcesChangedEvent(ResourceType type, long newAmount)
        {
            Type = type;
            NewAmount = newAmount;
        }
    }

    public readonly struct GemsChangedEvent
    {
        public readonly long NewAmount;

        public GemsChangedEvent(long newAmount)
        {
            NewAmount = newAmount;
        }
    }

    public readonly struct BuildingUpgradeStartedEvent
    {
        public readonly int SlotIndex;
        public readonly int TargetLevel;

        public BuildingUpgradeStartedEvent(int slotIndex, int targetLevel)
        {
            SlotIndex = slotIndex;
            TargetLevel = targetLevel;
        }
    }

    public readonly struct BuildingUpgradeCompletedEvent
    {
        public readonly int SlotIndex;
        public readonly int NewLevel;

        public BuildingUpgradeCompletedEvent(int slotIndex, int newLevel)
        {
            SlotIndex = slotIndex;
            NewLevel = newLevel;
        }
    }

    public readonly struct TroopsQueuedEvent
    {
        public readonly TroopType Type;
        public readonly int Tier;
        public readonly long Count;

        public TroopsQueuedEvent(TroopType type, int tier, long count)
        {
            Type = type;
            Tier = tier;
            Count = count;
        }
    }

    public readonly struct TroopsTrainedEvent
    {
        public readonly TroopType Type;
        public readonly int Tier;
        public readonly long Count;

        public TroopsTrainedEvent(TroopType type, int tier, long count)
        {
            Type = type;
            Tier = tier;
            Count = count;
        }
    }

    public readonly struct CombatResolvedEvent
    {
        public readonly bool AttackerWon;

        public CombatResolvedEvent(bool attackerWon)
        {
            AttackerWon = attackerWon;
        }
    }

    public readonly struct PurchaseCompletedEvent
    {
        public readonly string ProductId;

        public PurchaseCompletedEvent(string productId)
        {
            ProductId = productId;
        }
    }

    public readonly struct GameStateLoadedEvent
    {
    }
}
