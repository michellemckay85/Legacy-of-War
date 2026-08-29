using System.Collections.Generic;
using LegacyOfWar.City;
using LegacyOfWar.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LegacyOfWar.UI
{
    public class BuildingRowUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text nameLabel;
        [SerializeField] private TMP_Text levelLabel;
        [SerializeField] private TMP_Text costLabel;
        [SerializeField] private Button upgradeButton;
        [SerializeField] private TimerLabel timerLabel;

        private int _slotIndex;

        public void Bind(int slotIndex)
        {
            _slotIndex = slotIndex;
            if (upgradeButton != null)
            {
                upgradeButton.onClick.RemoveAllListeners();
                upgradeButton.onClick.AddListener(OnUpgradeClicked);
            }
            Refresh();
        }

        private void OnEnable()
        {
            EventBus.Subscribe<BuildingUpgradeStartedEvent>(OnUpgradeStarted);
            EventBus.Subscribe<BuildingUpgradeCompletedEvent>(OnUpgradeCompleted);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<BuildingUpgradeStartedEvent>(OnUpgradeStarted);
            EventBus.Unsubscribe<BuildingUpgradeCompletedEvent>(OnUpgradeCompleted);
        }

        public void Refresh()
        {
            var building = CityGrid.Instance.GetBuilding(_slotIndex);
            if (building == null)
            {
                return;
            }

            var definition = CityGrid.Instance.GetDefinition(building.type);
            if (nameLabel != null)
            {
                nameLabel.text = definition != null ? definition.displayName : building.type.ToString();
            }
            if (levelLabel != null)
            {
                levelLabel.text = $"Lv. {building.level}";
            }

            var upgrading = CityGrid.Instance.Queue.IsSlotUpgrading(_slotIndex);
            if (upgradeButton != null)
            {
                upgradeButton.interactable = !upgrading;
            }

            var nextLevelData = definition != null ? definition.GetLevelData(building.level + 1) : null;
            if (costLabel != null)
            {
                costLabel.text = nextLevelData != null ? BuildCostSummary(nextLevelData) : "Max Level";
            }

            if (timerLabel == null)
            {
                return;
            }

            if (!upgrading)
            {
                timerLabel.Stop();
                return;
            }

            foreach (var entry in CityGrid.Instance.Queue.ActiveEntries)
            {
                if (entry.slotIndex == _slotIndex)
                {
                    timerLabel.StartCountdown(entry.endUtcTicks);
                    break;
                }
            }
        }

        private static string BuildCostSummary(BuildingLevelData levelData)
        {
            var parts = new List<string>();
            foreach (var cost in levelData.upgradeCost)
            {
                parts.Add($"{cost.type}: {cost.amount}");
            }
            return string.Join("  ", parts);
        }

        private void OnUpgradeClicked()
        {
            CityGrid.Instance.TryStartUpgrade(_slotIndex);
            Refresh();
        }

        private void OnUpgradeStarted(BuildingUpgradeStartedEvent evt)
        {
            if (evt.SlotIndex == _slotIndex)
            {
                Refresh();
            }
        }

        private void OnUpgradeCompleted(BuildingUpgradeCompletedEvent evt)
        {
            if (evt.SlotIndex == _slotIndex)
            {
                Refresh();
            }
        }
    }
}
