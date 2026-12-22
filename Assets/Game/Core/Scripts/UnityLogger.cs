using UnityEngine;

namespace Game.Core
{
    /// <summary>Writes to the Unity Console and the player log.</summary>
    public sealed class UnityLogger : ILogger
    {
        [HideInCallstack]
        public void Log(LogLevel level, string message)
        {
            // Unity shows Debug and Info the same way, so the level is part of the text.
            string text = $"[{level}] {message}";

            switch (level)
            {
                case LogLevel.Error:
                    Debug.LogError(text);
                    break;
                case LogLevel.Warning:
                    Debug.LogWarning(text);
                    break;
                default:
                    Debug.Log(text);
                    break;
            }
        }
    }
}
