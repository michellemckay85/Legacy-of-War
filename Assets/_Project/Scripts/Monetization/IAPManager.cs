using LegacyOfWar.Core;
using UnityEngine;
using UnityEngine.Purchasing;

namespace LegacyOfWar.Monetization
{
    /// <summary>
    /// Wraps Unity IAP (com.unity.purchasing). Requires that package installed
    /// and the products below created with matching IDs in App Store Connect
    /// and the Google Play Console. See README "In-App Purchase setup".
    /// </summary>
    public class IAPManager : Singleton<IAPManager>, IStoreListener
    {
        private IStoreController _storeController;
        private IExtensionProvider _extensionProvider;
        private IReceiptValidator _receiptValidator;

        public CurrencyWallet Wallet { get; private set; } = new CurrencyWallet();
        public VIPSystem Vip { get; private set; } = new VIPSystem();
        public bool IsInitialized => _storeController != null && _extensionProvider != null;

        public void InitializeDefaults()
        {
            Wallet = new CurrencyWallet();
            Vip = new VIPSystem();
            _receiptValidator ??= new LocalReceiptValidator();

            if (!IsInitialized)
            {
                InitializePurchasing();
            }
        }

        private void InitializePurchasing()
        {
            _receiptValidator ??= new LocalReceiptValidator();
            var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());
            foreach (var product in IAPCatalog.Products)
            {
                builder.AddProduct(product.id, product.type);
            }
            UnityPurchasing.Initialize(this, builder);
        }

        private void Update()
        {
            if (Vip.VipMonthlyActive && GameClock.HasPassed(Vip.VipMonthlyExpiresUtcTicks))
            {
                Vip.VipMonthlyActive = false;
            }
        }

        public void BuyProduct(string productId)
        {
            if (!IsInitialized)
            {
                Debug.LogWarning("LegacyOfWar: IAP store is not initialized yet.");
                return;
            }

            var product = _storeController.products.WithID(productId);
            if (product == null || !product.availableToPurchase)
            {
                Debug.LogWarning($"LegacyOfWar: product '{productId}' is not available to purchase.");
                return;
            }

            _storeController.InitiatePurchase(product);
        }

        public bool SpendGems(long amount)
        {
            return Wallet.TrySpend(amount);
        }

        public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
        {
            _storeController = controller;
            _extensionProvider = extensions;
        }

        public void OnInitializeFailed(InitializationFailureReason error)
        {
            Debug.LogError($"LegacyOfWar: IAP initialization failed: {error}");
        }

        public void OnInitializeFailed(InitializationFailureReason error, string message)
        {
            Debug.LogError($"LegacyOfWar: IAP initialization failed: {error} - {message}");
        }

        public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
        {
            var product = args.purchasedProduct;

            if (_receiptValidator == null || !_receiptValidator.Validate(product))
            {
                Debug.LogError($"LegacyOfWar: receipt validation failed for '{product.definition.id}'; purchase not granted.");
                return PurchaseProcessingResult.Complete;
            }

            GrantProduct(product.definition.id);
            EventBus.Publish(new PurchaseCompletedEvent(product.definition.id));
            return PurchaseProcessingResult.Complete;
        }

        public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
        {
            Debug.LogWarning($"LegacyOfWar: purchase failed for '{product.definition.id}': {failureReason}");
        }

        public void OnPurchaseFailed(Product product, PurchaseFailureDescription failureDescription)
        {
            Debug.LogWarning($"LegacyOfWar: purchase failed for '{product.definition.id}': {failureDescription.reason} - {failureDescription.message}");
        }

        private void GrantProduct(string productId)
        {
            var definition = IAPCatalog.Get(productId);
            if (definition == null)
            {
                Debug.LogWarning($"LegacyOfWar: no catalog entry for purchased product '{productId}'.");
                return;
            }

            if (definition.gemsGranted > 0)
            {
                Wallet.Add(definition.gemsGranted);
                Vip.AddPoints(definition.gemsGranted);
            }

            if (productId == IAPProductIds.VipMonthly)
            {
                Vip.VipMonthlyActive = true;
                Vip.VipMonthlyExpiresUtcTicks = GameClock.SecondsFromNow(30 * 24 * 3600);
            }
        }

        public MonetizationSaveData CaptureState()
        {
            return new MonetizationSaveData
            {
                gems = Wallet.Gems,
                vipPoints = Vip.VipPoints,
                vipMonthlyActive = Vip.VipMonthlyActive,
                vipMonthlyExpiresUtcTicks = Vip.VipMonthlyExpiresUtcTicks
            };
        }

        public void RestoreState(MonetizationSaveData data)
        {
            InitializeDefaults();
            if (data == null)
            {
                return;
            }

            Wallet.Set(data.gems);
            Vip.SetPoints(data.vipPoints);
            Vip.VipMonthlyActive = data.vipMonthlyActive;
            Vip.VipMonthlyExpiresUtcTicks = data.vipMonthlyExpiresUtcTicks;
        }
    }
}
