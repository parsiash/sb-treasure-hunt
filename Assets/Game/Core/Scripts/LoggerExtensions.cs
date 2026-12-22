using UnityEngine;

namespace Game.Core
{
    /// <summary>A shortcut for each log level, such as <c>logger.Error("...")</c>.</summary>
    public static class LoggerExtensions
    {
        // Hidden from the call stack, so the Console points at the code that logged.
        [HideInCallstack]
        public static void Debug(this ILogger logger, string message)
        {
            logger.Log(LogLevel.Debug, message);
        }

        [HideInCallstack]
        public static void Info(this ILogger logger, string message)
        {
            logger.Log(LogLevel.Info, message);
        }

        [HideInCallstack]
        public static void Warning(this ILogger logger, string message)
        {
            logger.Log(LogLevel.Warning, message);
        }

        [HideInCallstack]
        public static void Error(this ILogger logger, string message)
        {
            logger.Log(LogLevel.Error, message);
        }
    }
}
