using System;
using LegacyOfWar.Core;

namespace LegacyOfWar.Alliance
{
    public class AllianceManager : Singleton<AllianceManager>
    {
        public Alliance CurrentAlliance { get; private set; }

        public void InitializeDefaults()
        {
            CurrentAlliance = null;
        }

        public bool CreateAlliance(string name, string tag, string description)
        {
            if (CurrentAlliance != null || string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(tag))
            {
                return false;
            }

            CurrentAlliance = new Alliance
            {
                id = Guid.NewGuid().ToString("N"),
                name = name,
                tag = tag,
                description = description
            };

            CurrentAlliance.members.Add(new AllianceMember
            {
                playerId = PlayerProfile.PlayerId,
                displayName = PlayerProfile.DisplayName,
                role = AllianceRole.Leader,
                joinedAtUtcTicks = GameClock.UtcNowTicks
            });

            return true;
        }

        public bool LeaveAlliance()
        {
            if (CurrentAlliance == null)
            {
                return false;
            }

            CurrentAlliance = null;
            return true;
        }

        public AllianceSaveData CaptureState()
        {
            return new AllianceSaveData { alliance = CurrentAlliance };
        }

        public void RestoreState(AllianceSaveData data)
        {
            CurrentAlliance = data?.alliance;
        }
    }
}
