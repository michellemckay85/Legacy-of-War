using System.Collections.Generic;
using UnityEngine;

namespace LegacyOfWar.Military
{
    [CreateAssetMenu(fileName = "TroopDefinition", menuName = "LegacyOfWar/Troop Definition")]
    public class TroopDefinition : ScriptableObject
    {
        public TroopType type;
        public string displayName;
        public Sprite icon;
        public List<TroopTierData> tiers = new List<TroopTierData>();

        public int MaxTier => tiers.Count > 0 ? tiers[tiers.Count - 1].tier : 0;

        public TroopTierData GetTier(int tier)
        {
            for (var i = 0; i < tiers.Count; i++)
            {
                if (tiers[i].tier == tier)
                {
                    return tiers[i];
                }
            }
            return null;
        }
    }
}
