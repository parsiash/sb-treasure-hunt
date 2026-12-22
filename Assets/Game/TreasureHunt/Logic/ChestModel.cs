using System;

namespace Game.TreasureHunt
{
    /// <summary>State of one chest, including its opening. Only <see cref="TreasureHuntSystem"/> changes it.</summary>
    public sealed class ChestModel
    {
        public bool HasReward { get; }
        public TimeSpan OpeningDuration { get; }
        public ChestState State { get; internal set; }

        /// <summary>Only meaningful while the chest is opening.</summary>
        public DateTime OpeningStartedAt { get; internal set; }

        /// <summary>The earliest time the opening can complete. Only meaningful while the chest is opening.</summary>
        public DateTime OpeningEndsAt => OpeningStartedAt + OpeningDuration;

        public ChestModel(bool hasReward, TimeSpan openingDuration)
        {
            HasReward = hasReward;
            OpeningDuration = openingDuration;
            State = ChestState.Closed;
        }
    }
}
