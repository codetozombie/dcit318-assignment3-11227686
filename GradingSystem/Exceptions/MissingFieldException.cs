namespace GradingSystem.Exceptions
{
    /// <summary>
    /// Exception thrown when required fields are missing from input data
    /// </summary>
    public class MissingFieldException : Exception
    {
        public MissingFieldException(string message) : base(message)
        {
        }

        public MissingFieldException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}