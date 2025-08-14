namespace WarehouseManagement.Exceptions
{
    /// <summary>
    /// Exception thrown when attempting to access an item that does not exist
    /// </summary>
    public class ItemNotFoundException : Exception
    {
        public ItemNotFoundException(string message) : base(message)
        {
        }

        public ItemNotFoundException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}