using WarehouseManagement.Interfaces;

namespace WarehouseManagement.Models
{
    /// <summary>
    /// Represents a grocery item in the warehouse inventory
    /// </summary>
    public class GroceryItem : IInventoryItem
    {
        public int Id { get; }
        public string Name { get; }
        public int Quantity { get; set; }
        public DateTime ExpiryDate { get; }

        /// <summary>
        /// Initializes a new instance of the GroceryItem class
        /// </summary>
        /// <param name="id">Unique item identifier</param>
        /// <param name="name">Item name</param>
        /// <param name="quantity">Current stock quantity</param>
        /// <param name="expiryDate">Expiration date</param>
        public GroceryItem(int id, string name, int quantity, DateTime expiryDate)
        {
            Id = id;
            Name = name;
            Quantity = quantity;
            ExpiryDate = expiryDate;
        }

        public override string ToString()
        {
            return $"Grocery [ID: {Id}, Name: {Name}, Quantity: {Quantity}, Expiry: {ExpiryDate:yyyy-MM-dd}]";
        }
    }
}