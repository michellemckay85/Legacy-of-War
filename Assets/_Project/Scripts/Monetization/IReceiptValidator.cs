using UnityEngine.Purchasing;

namespace LegacyOfWar.Monetization
{
    public interface IReceiptValidator
    {
        bool Validate(Product product);
    }

    /// <summary>
    /// Trusts the local receipt unconditionally. This is NOT safe to ship --
    /// a jailbroken/rooted device or a modified client can fake a "successful"
    /// purchase locally. Before release, replace this with a validator that
    /// sends the receipt to your own backend, which calls Apple's App Store
    /// Server API / Google Play Developer API to confirm the purchase really
    /// happened before granting any reward. See README "In-App Purchase setup".
    /// </summary>
    public class LocalReceiptValidator : IReceiptValidator
    {
        public bool Validate(Product product)
        {
            return product != null && product.hasReceipt;
        }
    }
}
