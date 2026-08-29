using LegacyOfWar.Core;
using LegacyOfWar.Economy;
using LegacyOfWar.Monetization;
using TMPro;
using UnityEngine;

namespace LegacyOfWar.UI
{
    public class ResourceBarUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text foodText;
        [SerializeField] private TMP_Text lumberText;
        [SerializeField] private TMP_Text oreText;
        [SerializeField] private TMP_Text goldText;
        [SerializeField] private TMP_Text gemsText;

        private void OnEnable()
        {
            EventBus.Subscribe<ResourcesChangedEvent>(OnResourcesChanged);
            EventBus.Subscribe<GemsChangedEvent>(OnGemsChanged);
            EventBus.Subscribe<GameStateLoadedEvent>(OnGameStateLoaded);
            RefreshAll();
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<ResourcesChangedEvent>(OnResourcesChanged);
            EventBus.Unsubscribe<GemsChangedEvent>(OnGemsChanged);
            EventBus.Unsubscribe<GameStateLoadedEvent>(OnGameStateLoaded);
        }

        private void OnGameStateLoaded(GameStateLoadedEvent evt) => RefreshAll();

        private void RefreshAll()
        {
            if (ResourceManager.Instance == null)
            {
                return;
            }

            SetResourceText(foodText, ResourceType.Food);
            SetResourceText(lumberText, ResourceType.Lumber);
            SetResourceText(oreText, ResourceType.Ore);
            SetResourceText(goldText, ResourceType.Gold);

            if (gemsText != null && IAPManager.Instance != null)
            {
                gemsText.text = IAPManager.Instance.Wallet.Gems.ToString();
            }
        }

        private static void SetResourceText(TMP_Text text, ResourceType type)
        {
            if (text == null)
            {
                return;
            }

            text.text = $"{ResourceManager.Instance.GetAmount(type)}/{ResourceManager.Instance.GetCapacity(type)}";
        }

        private void OnResourcesChanged(ResourcesChangedEvent evt)
        {
            switch (evt.Type)
            {
                case ResourceType.Food:
                    SetResourceText(foodText, ResourceType.Food);
                    break;
                case ResourceType.Lumber:
                    SetResourceText(lumberText, ResourceType.Lumber);
                    break;
                case ResourceType.Ore:
                    SetResourceText(oreText, ResourceType.Ore);
                    break;
                case ResourceType.Gold:
                    SetResourceText(goldText, ResourceType.Gold);
                    break;
            }
        }

        private void OnGemsChanged(GemsChangedEvent evt)
        {
            if (gemsText != null)
            {
                gemsText.text = evt.NewAmount.ToString();
            }
        }
    }
}
