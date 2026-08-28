using System;

namespace LegacyOfWar.Alliance
{
    [Serializable]
    public class AllianceMember
    {
        public string playerId;
        public string displayName;
        public AllianceRole role;
        public long power;
        public long joinedAtUtcTicks;
    }
}
