namespace Game.Core
{
    /// <summary>Source of random numbers for the game logic.</summary>
    public interface IRandom
    {
        /// <summary>Returns a value in [minInclusive, maxExclusive).</summary>
        int Range(int minInclusive, int maxExclusive);
    }
}
