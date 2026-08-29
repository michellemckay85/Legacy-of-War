using System.Collections.Generic;
using LegacyOfWar.Core;
using LegacyOfWar.Military;
using UnityEngine;

namespace LegacyOfWar.UI
{
    public class TrainingPanelUI : MonoBehaviour
    {
        [SerializeField] private TroopTrainingRowUI rowPrefab;
        [SerializeField] private Transform rowContainer;

        private readonly List<TroopTrainingRowUI> _rows = new List<TroopTrainingRowUI>();

        private void OnEnable()
        {
            EventBus.Subscribe<GameStateLoadedEvent>(OnGameStateLoaded);
            Populate();
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<GameStateLoadedEvent>(OnGameStateLoaded);
        }

        private void OnGameStateLoaded(GameStateLoadedEvent evt) => Populate();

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

            if (rowPrefab == null || rowContainer == null || TroopManager.Instance == null)
            {
                return;
            }

            TroopManager.Instance.EnsureRuntimeData();
            if (TroopManager.Instance.Catalog == null)
            {
                return;
            }

            foreach (var definition in TroopManager.Instance.Catalog.definitions)
            {
                if (definition == null)
                {
                    continue;
                }

                foreach (var tierData in definition.tiers)
                {
                    var row = Instantiate(rowPrefab, rowContainer);
                    row.Bind(definition.type, tierData.tier);
                    _rows.Add(row);
                }
            }
        }
    }
}
