using System.Collections.Generic;
using LegacyOfWar.City;
using UnityEngine;

namespace LegacyOfWar.UI
{
    public class BuildMenuUI : MonoBehaviour
    {
        [SerializeField] private BuildingRowUI rowPrefab;
        [SerializeField] private Transform rowContainer;

        private readonly List<BuildingRowUI> _rows = new List<BuildingRowUI>();

        private void OnEnable()
        {
            Populate();
        }

        private void Populate()
        {
            foreach (var row in _rows)
            {
                if (row != null)
                {
                    Destroy(row.gameObject);
                }
            }
            _rows.Clear();

            if (rowPrefab == null || rowContainer == null || CityGrid.Instance == null)
            {
                return;
            }

            for (var i = 0; i < CityGrid.Instance.Buildings.Count; i++)
            {
                var row = Instantiate(rowPrefab, rowContainer);
                row.Bind(i);
                _rows.Add(row);
            }
        }
    }
}
