using System;
using System.Collections.Generic;

namespace Game.TreasureHunt
{
    /// <summary>State of the current round. Only <see cref="TreasureHuntSystem"/> changes it.</summary>
    public sealed class TreasureHuntModel
    {
        public RoundPhase Phase { get; internal set; } = RoundPhase.Idle;
        public int Seed { get; internal set; }
        public int WinningChestIndex { get; internal set; }
        public int AttemptsLeft { get; internal set; }

        /// <summary>The chest being opened, or null when none is.</summary>
        public int? OpeningChestIndex { get; internal set; }

        /// <summary>Only meaningful while <see cref="OpeningChestIndex"/> is set.</summary>
        public double OpeningStartedAt { get; internal set; }

        public IReadOnlyList<ChestState> Chests => ChestStates;

        internal ChestState[] ChestStates { get; set; } = Array.Empty<ChestState>();
    }
}
