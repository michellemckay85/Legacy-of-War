using System.Collections.Generic;
using UnityEngine;

namespace LegacyOfWar.Military
{
    [CreateAssetMenu(fileName = "TroopCatalog", menuName = "LegacyOfWar/Troop Catalog")]
    public class TroopCatalog : ScriptableObject
    {
        public List<TroopDefinition> definitions = new List<TroopDefinition>();

        private Dictionary<TroopType, TroopDefinition> _lookup;

        public TroopDefinition Get(TroopType type)
        {
            EnsureLookup();
            _lookup.TryGetValue(type, out var definition);
            return definition;
        }

        private void EnsureLookup()
        {
            if (_lookup != null && _lookup.Count == definitions.Count)
            {
                return;
            }

            _lookup = new Dictionary<TroopType, TroopDefinition>();
            foreach (var definition in definitions)
            {
                if (definition != null)
                {
                    _lookup[definition.type] = definition;
                }
            }
        }

        private void OnEnable()
        {
            _lookup = null;
        }
    }
}
