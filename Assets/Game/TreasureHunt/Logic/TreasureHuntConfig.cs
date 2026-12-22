using System;

namespace Game.TreasureHunt
{
    public sealed class TreasureHuntConfig
    {
        public int ChestCount { get; }
        public int AttemptCount { get; }
        public TimeSpan OpeningDuration { get; }

        public TreasureHuntConfig(int chestCount, int attemptCount, TimeSpan openingDuration)
        {
            ChestCount = chestCount;
            AttemptCount = attemptCount;
            OpeningDuration = openingDuration;
        }
    }
}
