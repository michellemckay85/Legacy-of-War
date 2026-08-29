using LegacyOfWar.Monetization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LegacyOfWar.UI
{
    public class ShopRowUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text nameLabel;
        [SerializeField] private Button buyButton;

        private string _productId;

        public void Bind(string productId, string displayName)
        {
            _productId = productId;
            if (nameLabel != null)
            {
                nameLabel.text = displayName;
            }

            if (buyButton != null)
            {
                buyButton.onClick.RemoveAllListeners();
                buyButton.onClick.AddListener(OnBuyClicked);
            }
        }

        private void OnBuyClicked()
        {
            IAPManager.Instance.BuyProduct(_productId);
        }
    }
}
