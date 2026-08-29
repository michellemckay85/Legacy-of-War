using System.Collections.Generic;
using UnityEngine;

namespace LegacyOfWar.City
{
    [CreateAssetMenu(fileName = "BuildingCatalog", menuName = "LegacyOfWar/Building Catalog")]
    public class BuildingCatalog : ScriptableObject
    {
        public List<BuildingDefinition> definitions = new List<BuildingDefinition>();

        private Dictionary<BuildingType, BuildingDefinition> _lookup;

        public BuildingDefinition Get(BuildingType type)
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

            _lookup = new Dictionary<BuildingType, BuildingDefinition>();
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
