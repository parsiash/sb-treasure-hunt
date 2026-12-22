using System;
using System.Collections.Generic;

namespace Game.TreasureHunt
{
    /// <summary>State of one round. Only <see cref="TreasureHuntSystem"/> changes it.</summary>
    public sealed class TreasureHuntModel
    {
        public int Seed { get; }
        public IReadOnlyList<ChestModel> Chests { get; }
        public RoundPhase Phase { get; internal set; }
        public int AttemptsLeft { get; internal set; }

        /// <summary>The chest being opened, or null when none is.</summary>
        public int? OpeningChestIndex { get; internal set; }

        /// <summary>Only meaningful while <see cref="OpeningChestIndex"/> is set.</summary>
        public double OpeningStartedAt { get; internal set; }

        /// <summary>Creates the idle state, before any round has started.</summary>
        public TreasureHuntModel()
        {
            Chests = Array.Empty<ChestModel>();
            Phase = RoundPhase.Idle;
        }

        /// <summary>Creates a round that is ready to be played.</summary>
        public TreasureHuntModel(int seed, IReadOnlyList<ChestModel> chests, int attemptCount)
        {
            Seed = seed;
            Chests = chests;
            AttemptsLeft = attemptCount;
            Phase = RoundPhase.Playing;
        }
    }
}
