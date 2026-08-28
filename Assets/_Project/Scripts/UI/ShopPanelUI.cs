using LegacyOfWar.Core;
using LegacyOfWar.Monetization;
using TMPro;
using UnityEngine;

namespace LegacyOfWar.UI
{
    public class ShopPanelUI : MonoBehaviour
    {
        [SerializeField] private ShopRowUI rowPrefab;
        [SerializeField] private Transform rowContainer;
        [SerializeField] private TMP_Text gemsBalanceLabel;

        private void OnEnable()
        {
            Populate();
            EventBus.Subscribe<GemsChangedEvent>(OnGemsChanged);
            RefreshBalance();
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<GemsChangedEvent>(OnGemsChanged);
        }

        private void Populate()
        {
            if (rowPrefab == null || rowContainer == null)
            {
                return;
            }

            foreach (Transform child in rowContainer)
            {
                Destroy(child.gameObject);
            }

            foreach (var product in IAPCatalog.Products)
            {
                var row = Instantiate(rowPrefab, rowContainer);
                row.Bind(product.id, product.displayName);
            }
        }

        private void RefreshBalance()
        {
            if (gemsBalanceLabel != null && IAPManager.Instance != null)
            {
                gemsBalanceLabel.text = IAPManager.Instance.Wallet.Gems.ToString();
            }
        }

        private void OnGemsChanged(GemsChangedEvent evt)
        {
            if (gemsBalanceLabel != null)
            {
                gemsBalanceLabel.text = evt.NewAmount.ToString();
            }
        }
    }
}
