using System;

namespace Game.Core
{
    /// <summary>Tells the current time, so its source can be replaced.</summary>
    public interface ITime
    {
        DateTime UtcNow { get; }
    }
}
