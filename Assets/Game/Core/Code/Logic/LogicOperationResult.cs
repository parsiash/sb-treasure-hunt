namespace Game.Core
{
    /// <summary>Whether a logic operation was carried out. A failed operation changes no state.</summary>
    public readonly struct LogicOperationResult
    {
        public bool IsSuccess { get; }

        /// <summary>Why the operation failed, if a reason was given.</summary>
        public string ErrorMessage { get; }

        private LogicOperationResult(bool isSuccess, string errorMessage)
        {
            IsSuccess = isSuccess;
            ErrorMessage = errorMessage;
        }

        public static LogicOperationResult Success()
        {
            return new LogicOperationResult(true, null);
        }

        public static LogicOperationResult Fail(string errorMessage = null)
        {
            return new LogicOperationResult(false, errorMessage);
        }
    }
}
