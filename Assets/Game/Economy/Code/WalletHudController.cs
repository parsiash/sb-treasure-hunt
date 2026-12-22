using System;
using System.Collections.Generic;

namespace Game.Economy
{
    /// <summary>Keeps one counter per catalog resource in step with the wallet.</summary>
    public sealed class WalletHudController : IDisposable
    {
        private readonly WalletSystem _wallet;
        private readonly Dictionary<string, ResourceCounterView> _counters = new Dictionary<string, ResourceCounterView>();

        public WalletHudController(WalletSystem wallet, ResourceCatalog catalog, ResourceIcons icons, WalletHudView view)
        {
            _wallet = wallet;

            foreach (ResourceDefinition resource in catalog.Resources)
            {
                _counters.Add(resource.Id, view.AddCounter(resource.DisplayName, icons.GetIcon(resource.Id)));
                ShowAmount(resource.Id);
            }

            _wallet.Changed += ShowAmount;
        }

        /// <summary>Stops listening to the wallet.</summary>
        public void Dispose()
        {
            _wallet.Changed -= ShowAmount;
        }

        private void ShowAmount(string resourceId)
        {
            _counters[resourceId].ShowAmount(_wallet.Model.Amounts[resourceId]);
        }
    }
}
