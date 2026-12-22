using System;
using System.Linq;
using Game.Core;
using Game.Rewards;
using UnityEngine;

namespace Game.TreasureHunt
{
    /// <summary>The Inspector version of <see cref="TreasureHuntConfig"/>.</summary>
    [CreateAssetMenu(fileName = nameof(TreasureHuntConfig), menuName = "Game/Treasure Hunt Config")]
    public sealed class TreasureHuntConfigAsset : ConfigAsset<TreasureHuntConfig>
    {
        [SerializeField, Min(1)] private int chestCount = 1;
        [SerializeField, Min(1)] private int attemptCount = 1;
        [SerializeField, Min(0)] private float openingSeconds;
        [SerializeField] private RewardFields[] rewards;

        public override TreasureHuntConfig ToConfig()
        {
            return new TreasureHuntConfig(
                chestCount,
                attemptCount,
                TimeSpan.FromSeconds(openingSeconds),
                new RewardTable(rewards
                    .Select(reward => new RewardTableEntry(reward.ResourceId, reward.MinAmount, reward.MaxAmount))
                    .ToArray()));
        }

        /// <summary>The Inspector fields of one <see cref="RewardTableEntry"/>.</summary>
        [Serializable]
        private sealed class RewardFields
        {
            [SerializeField] private string resourceId;
            [SerializeField, Min(1)] private int minAmount = 1;
            [SerializeField, Min(1)] private int maxAmount = 1;

            public string ResourceId => resourceId;
            public int MinAmount => minAmount;
            public int MaxAmount => maxAmount;
        }
    }
}
