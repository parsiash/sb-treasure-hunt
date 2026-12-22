using System;
using Game.Core;

namespace Game.Economy
{
    /// <summary>The rules of the wallet, and the only thing that changes it.</summary>
    public sealed class WalletSystem
    {
        /// <summary>Raised after an amount changes, with the id of that resource.</summary>
        public event Action<string> Changed;

        public WalletModel Model { get; }

        public WalletSystem(ResourceCatalog catalog)
        {
            Model = new WalletModel(catalog);
        }

        /// <summary>Adds to what the player already has. Fails for an unknown resource or an amount that isn't positive.</summary>
        public LogicOperationResult Add(Resource resource)
        {
            if (resource.Id == null || !Model.Amounts.TryGetValue(resource.Id, out long currentAmount))
            {
                return LogicOperationResult.Fail($"Resource '{resource.Id}' is not in the catalog.");
            }

            if (resource.Amount <= 0)
            {
                return LogicOperationResult.Fail($"Can't add {resource.Amount} of '{resource.Id}'. The amount must be positive.");
            }

            Model.SetAmount(resource.Id, currentAmount + resource.Amount);
            Changed?.Invoke(resource.Id);
            return LogicOperationResult.Success();
        }
    }
}
