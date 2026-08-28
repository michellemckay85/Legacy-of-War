using System;
using System.Collections.Generic;

namespace LegacyOfWar.Alliance
{
    /// <summary>
    /// Data shape for an alliance. Populating this from other real players
    /// requires a backend service (see README "Multiplayer roadmap") --
    /// today AllianceManager only ever puts the local player in one.
    /// </summary>
    [Serializable]
    public class Alliance
    {
        public string id;
        public string name;
        public string tag;
        public string description;
        public int maxMembers = 100;
        public int helpPoints;
        public List<AllianceMember> members = new List<AllianceMember>();
    }
}
