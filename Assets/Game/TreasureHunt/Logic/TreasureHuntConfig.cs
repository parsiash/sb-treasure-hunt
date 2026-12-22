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
            ChestCount = chestCount;
            AttemptCount = attemptCount;
            OpeningDuration = openingDuration;
            RewardTable = rewardTable;
        }
    }
}
