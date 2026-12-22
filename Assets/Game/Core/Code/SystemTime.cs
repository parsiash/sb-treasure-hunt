using System;

namespace Game.Core
{
    /// <summary>Reads the time from the device clock.</summary>
    public sealed class SystemTime : ITime
    {
        public DateTime UtcNow => DateTime.UtcNow;
    }
}
