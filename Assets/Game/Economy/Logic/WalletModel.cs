using System.Collections.Generic;

namespace Game.Economy
{
    /// <summary>How much of each resource the player has. Only <see cref="WalletSystem"/> changes it.</summary>
    public sealed class WalletModel
    {
        private readonly Dictionary<string, long> _amounts = new Dictionary<string, long>();

        /// <summary>Amount by resource id. Has an entry for every resource in the catalog, even at 0.</summary>
        public IReadOnlyDictionary<string, long> Amounts => _amounts;

        public WalletModel(ResourceCatalog catalog)
        {
            foreach (ResourceDefinition resource in catalog.Resources)
            {
                _amounts.Add(resource.Id, 0);
            }
        }

        internal void SetAmount(string resourceId, long amount)
        {
            _amounts[resourceId] = amount;
        }
    }
}
