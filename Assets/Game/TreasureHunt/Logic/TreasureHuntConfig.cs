namespace Game.TreasureHunt
{
    public sealed class TreasureHuntConfig
    {
        public int ChestCount { get; }
        public int AttemptCount { get; }
        public double OpeningDurationSeconds { get; }

        public TreasureHuntConfig(int chestCount, int attemptCount, double openingDurationSeconds)
        {
            ChestCount = chestCount;
            AttemptCount = attemptCount;
            OpeningDurationSeconds = openingDurationSeconds;
        }
    }
}
