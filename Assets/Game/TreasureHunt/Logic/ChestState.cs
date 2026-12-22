namespace Game.TreasureHunt
{
    /// <summary>What a chest is doing. Whether it holds a reward is in <see cref="ChestModel.HasReward"/>.</summary>
    public enum ChestState
    {
        Closed,
        Opening,
        Opened
    }
}
