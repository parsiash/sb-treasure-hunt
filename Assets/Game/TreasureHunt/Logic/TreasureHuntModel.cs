using System.Collections.Generic;
using Game.Economy;

namespace Game.TreasureHunt
{
    /// <summary>State of one round. Only <see cref="TreasureHuntSystem"/> changes it.</summary>
    public sealed class TreasureHuntModel
    {
        public int Seed { get; }
        public IReadOnlyList<ChestModel> Chests { get; }

        /// <summary>What winning this round gives. Rolled at the start, so it is known before the round is won.</summary>
        public Resource Reward { get; }

        public RoundPhase Phase { get; internal set; }
        public int AttemptsLeft { get; internal set; }

        /// <summary>The chest being opened, or null when none is.</summary>
        public int? OpeningChestIndex { get; internal set; }

        public TreasureHuntModel(int seed, IReadOnlyList<ChestModel> chests, Resource reward, int attemptCount)
        {
            Seed = seed;
            Chests = chests;
            Reward = reward;
            AttemptsLeft = attemptCount;
            Phase = RoundPhase.Playing;
        }
    }
}
