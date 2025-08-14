namespace GradingSystem.Exceptions
{
    /// <summary>
    /// Exception thrown when a score cannot be converted to an integer
    /// </summary>
    public class InvalidScoreFormatException : Exception
    {
        public InvalidScoreFormatException(string message) : base(message)
        {
        }

        public InvalidScoreFormatException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}