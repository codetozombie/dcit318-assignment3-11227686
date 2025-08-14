using InventorySystem.Interfaces;

namespace InventorySystem.Models
{
    /// <summary>
    /// Immutable record representing an inventory item
    /// </summary>
    public record InventoryItem(
        int Id,
        string Name,
        int Quantity,
        DateTime DateAdded
    ) : IInventoryEntity
    {
        /// <summary>
        /// Creates a copy of the inventory item with updated quantity
        /// </summary>
        /// <param name="newQuantity">The new quantity value</param>
        /// <returns>A new InventoryItem record with updated quantity</returns>
        public InventoryItem WithQuantity(int newQuantity)
        {
            return this with { Quantity = newQuantity };
        }

        /// <summary>
        /// Creates a copy of the inventory item with updated name
        /// </summary>
        /// <param name="newName">The new name value</param>
        /// <returns>A new InventoryItem record with updated name</returns>
        public InventoryItem WithName(string newName)
        {
            return this with { Name = newName };
        }

        public override string ToString()
        {
            return $"Item [ID: {Id}, Name: {Name}, Quantity: {Quantity}, Added: {DateAdded:yyyy-MM-dd}]";
        }
    }
}