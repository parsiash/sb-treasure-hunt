using System;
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
            if (entries.Count == 0)
            {
                throw new ArgumentException("The reward table is empty.");
            }

            Entries = entries;
        }

        /// <summary>Picks an entry, each equally likely, then an amount in its range.</summary>
        public IReward Roll(IRandom random)
        {
            RewardTableEntry entry = Entries[random.Range(0, Entries.Count)];
            int amount = random.Range(entry.MinAmount, entry.MaxAmount + 1);
            return new ResourceReward(new Resource(entry.ResourceId, amount));
        }

        /// <summary>Throws if a reward uses a resource that isn't in the catalog. Separate, because it needs both configs.</summary>
        public void EnsureResourcesExist(ResourceCatalog catalog)
        {
            foreach (RewardTableEntry entry in Entries)
            {
                if (!catalog.Contains(entry.ResourceId))
                {
                    throw new ArgumentException($"Reward resource '{entry.ResourceId}' is not in the catalog.");
                }
            }
        }
    }
}
