namespace Game.TreasureHunt
{
    /// <summary>State of one chest. Only <see cref="TreasureHuntSystem"/> changes it.</summary>
    public sealed class ChestModel
    {
        public bool HasReward { get; }
        public ChestState State { get; internal set; }

        public ChestModel(bool hasReward)
        {
            HasReward = hasReward;
            State = ChestState.Closed;
        }
    }
}
