namespace Game.TreasureHunt
{
    /// <summary>The statuses a chest can show. Owned by the view, so it needs no logic types.</summary>
    public enum ChestViewStatus
    {
        Closed,
        Opening,
        OpenedEmpty,
        OpenedWithReward
    }
}
