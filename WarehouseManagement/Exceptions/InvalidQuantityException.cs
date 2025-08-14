namespace WarehouseManagement.Exceptions
{
    /// <summary>
    /// Exception thrown when attempting to set an invalid quantity value
    /// </summary>
    public class InvalidQuantityException : Exception
    {
        public InvalidQuantityException(string message) : base(message)
        {
        }

        public InvalidQuantityException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}