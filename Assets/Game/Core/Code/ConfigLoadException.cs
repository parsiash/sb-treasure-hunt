using System;

namespace Game.Core
{
    /// <summary>A config is missing or invalid. The message says which one and why.</summary>
    public sealed class ConfigLoadException : Exception
    {
        public ConfigLoadException(string message, Exception innerException = null)
            : base(message, innerException)
        {
        }
    }
}
