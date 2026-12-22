using System.Collections.Generic;
using Game.Core;
using Game.Economy;

namespace Game.Rewards
{
    /// <summary>The possible rewards to pick from. Plain data, so it can come from an asset or a server.</summary>
    public sealed class RewardTable
    {
        public IReadOnlyList<RewardTableEntry> Entries { get; }

        public RewardTable(IReadOnlyList<RewardTableEntry> entries)
        {
            Entries = entries;
        }

        /// <summary>Picks an entry, each equally likely, then an amount in its range. Needs a valid table.</summary>
        public IReward Roll(IRandom random)
        {
            RewardTableEntry entry = Entries[random.Range(0, Entries.Count)];
            int amount = random.Range(entry.MinAmount, entry.MaxAmount + 1);
            return new ResourceReward(new Resource(entry.ResourceId, amount));
        }

        /// <summary>Checks that every possible roll can be added to a wallet using this catalog.</summary>
        public bool IsValid(ResourceCatalog catalog, out string errorMessage)
        {
            errorMessage = FindError(catalog);
            return errorMessage == null;
        }

        private string FindError(ResourceCatalog catalog)
        {
            if (Entries.Count == 0)
            {
                return "The reward table is empty.";
            }

            foreach (RewardTableEntry entry in Entries)
            {
                if (!catalog.Contains(entry.ResourceId))
                {
                    return $"Reward resource '{entry.ResourceId}' is not in the catalog.";
                }

                if (entry.MinAmount <= 0 || entry.MinAmount > entry.MaxAmount)
                {
                    return $"Reward '{entry.ResourceId}' has an invalid amount range: {entry.MinAmount} to {entry.MaxAmount}.";
                }
            }

            return null;
        }
    }
}
