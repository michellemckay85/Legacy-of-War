using System;
using UnityEngine;

namespace LegacyOfWar.Core
{
    public static class PlayerProfile
    {
        private const string PlayerIdKey = "law_player_id";
        private const string DisplayNameKey = "law_display_name";

        private static string _cachedPlayerId;

        public static string PlayerId
        {
            get
            {
                if (!string.IsNullOrEmpty(_cachedPlayerId))
                {
                    return _cachedPlayerId;
                }

                _cachedPlayerId = PlayerPrefs.GetString(PlayerIdKey, string.Empty);
                if (string.IsNullOrEmpty(_cachedPlayerId))
                {
                    _cachedPlayerId = Guid.NewGuid().ToString("N");
                    PlayerPrefs.SetString(PlayerIdKey, _cachedPlayerId);
                    PlayerPrefs.Save();
                }
                return _cachedPlayerId;
            }
        }

        public static string DisplayName
        {
            get => PlayerPrefs.GetString(DisplayNameKey, "Warlord");
            set
            {
                PlayerPrefs.SetString(DisplayNameKey, value);
                PlayerPrefs.Save();
            }
        }
    }
}
