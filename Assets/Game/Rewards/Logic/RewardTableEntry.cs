using System;

namespace Game.Rewards
{
    /// <summary>One possible reward: a resource and the range its amount is picked from, both ends included.</summary>
    public sealed class RewardTableEntry
    {
        public string ResourceId { get; }
        public int MinAmount { get; }
        public int MaxAmount { get; }

        public RewardTableEntry(string resourceId, int minAmount, int maxAmount)
        {
            if (minAmount <= 0 || minAmount > maxAmount)
            {
                throw new ArgumentException($"Reward '{resourceId}' has an invalid amount range: {minAmount} to {maxAmount}.");
            }

            ResourceId = resourceId;
            MinAmount = minAmount;
            MaxAmount = maxAmount;
        }
    }
}
