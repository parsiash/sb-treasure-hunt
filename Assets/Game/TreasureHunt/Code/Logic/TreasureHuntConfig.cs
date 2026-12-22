using System;
using Game.Rewards;

namespace Game.TreasureHunt
{
    /// <summary>The tunable values of a round. Plain data, so it can come from an asset or a server.</summary>
    public sealed class TreasureHuntConfig
    {
        public int ChestCount { get; }
        public int AttemptCount { get; }
        public TimeSpan OpeningDuration { get; }
        public RewardTable RewardTable { get; }

        public TreasureHuntConfig(int chestCount, int attemptCount, TimeSpan openingDuration, RewardTable rewardTable)
        {
            if (chestCount < 1)
            {
                throw new ArgumentException($"A round needs at least 1 chest, but has {chestCount}.");
            }

            if (attemptCount < 1)
            {
                throw new ArgumentException($"A round needs at least 1 attempt, but has {attemptCount}.");
            }

            if (openingDuration < TimeSpan.Zero)
            {
                throw new ArgumentException($"The opening duration can't be negative, but is {openingDuration}.");
            }

            ChestCount = chestCount;
            AttemptCount = attemptCount;
            OpeningDuration = openingDuration;
            RewardTable = rewardTable;
        }
    }
}
