namespace Game.TreasureHunt
{
    public readonly struct BeginOpeningResult
    {
        public bool Started { get; }

        /// <summary>The chest whose opening was cancelled by this one, or null if none was.</summary>
        public int? CancelledChestIndex { get; }

        public BeginOpeningResult(bool started, int? cancelledChestIndex)
        {
            Started = started;
            CancelledChestIndex = cancelledChestIndex;
        }
    }
}
