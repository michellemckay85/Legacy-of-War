using System.Collections.Generic;
using LegacyOfWar.City;
using LegacyOfWar.Core;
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
            EventBus.Subscribe<GameStateLoadedEvent>(OnGameStateLoaded);
            EventBus.Subscribe<BuildingUpgradeCompletedEvent>(OnUpgradeCompleted);
            Populate();
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<GameStateLoadedEvent>(OnGameStateLoaded);
            EventBus.Unsubscribe<BuildingUpgradeCompletedEvent>(OnUpgradeCompleted);
        }

        private void OnGameStateLoaded(GameStateLoadedEvent evt) => Populate();

        private void OnUpgradeCompleted(BuildingUpgradeCompletedEvent evt) => Populate();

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
