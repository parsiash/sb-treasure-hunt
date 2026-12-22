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
        [SerializeField, Min(1)] private int _chestCount = 1;
        [SerializeField, Min(1)] private int _attemptCount = 1;
        [SerializeField, Min(0)] private float _openingSeconds;
        [SerializeField] private RewardFields[] _rewards;

        public override TreasureHuntConfig ToConfig()
        {
            return new TreasureHuntConfig(
                _chestCount,
                _attemptCount,
                TimeSpan.FromSeconds(_openingSeconds),
                new RewardTable(_rewards
                    .Select(reward => new RewardTableEntry(reward.ResourceId, reward.MinAmount, reward.MaxAmount))
                    .ToArray()));
        }

        /// <summary>The Inspector fields of one <see cref="RewardTableEntry"/>.</summary>
        [Serializable]
        private sealed class RewardFields
        {
            [SerializeField] private string _resourceId;
            [SerializeField, Min(1)] private int _minAmount = 1;
            [SerializeField, Min(1)] private int _maxAmount = 1;

            public string ResourceId => _resourceId;
            public int MinAmount => _minAmount;
            public int MaxAmount => _maxAmount;
        }
    }
}
