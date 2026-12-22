namespace Game.Core
{
    /// <summary>Records what happens in the game, so where it goes can be replaced. See <see cref="LoggerExtensions"/> for shortcuts.</summary>
    public interface ILogger
    {
        void Log(LogLevel level, string message);
    }
}
