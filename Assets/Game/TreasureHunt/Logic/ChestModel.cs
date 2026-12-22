namespace Game.TreasureHunt
{
    /// <summary>State of one chest. Only <see cref="TreasureHuntSystem"/> changes it.</summary>
    public sealed class ChestModel
    {
        public ChestState State { get; internal set; } = ChestState.Closed;
        public bool HasReward { get; internal set; }
    }
}
