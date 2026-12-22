namespace Game.Core
{
    public interface IRandom
    {
        /// <summary>Returns a value in [minInclusive, maxExclusive).</summary>
        int Range(int minInclusive, int maxExclusive);
    }
}
