namespace WarehouseManagement.Exceptions
{
    /// <summary>
    /// Exception thrown when attempting to add an item with an ID that already exists
    /// </summary>
    public class DuplicateItemException : Exception
    {
        public DuplicateItemException(string message) : base(message)
        {
        }

        public DuplicateItemException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}