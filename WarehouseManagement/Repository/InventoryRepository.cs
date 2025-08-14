using WarehouseManagement.Interfaces;
using WarehouseManagement.Exceptions;

namespace WarehouseManagement.Repository
{
    /// <summary>
    /// Generic repository for managing inventory items
    /// </summary>
    /// <typeparam name="T">Type of inventory item that implements IInventoryItem</typeparam>
    public class InventoryRepository<T> where T : IInventoryItem
    {
        private readonly Dictionary<int, T> _items;

        public InventoryRepository()
        {
            _items = new Dictionary<int, T>();
        }

        /// <summary>
        /// Adds an item to the inventory
        /// </summary>
        /// <param name="item">The item to add</param>
        /// <exception cref="DuplicateItemException">Thrown if item ID already exists</exception>
        public void AddItem(T item)
        {
            if (_items.ContainsKey(item.Id))
            {
                throw new DuplicateItemException($"Item with ID {item.Id} already exists in inventory.");
            }
            
            _items[item.Id] = item;
        }

        /// <summary>
        /// Gets an item by its ID
        /// </summary>
        /// <param name="id">The item ID to search for</param>
        /// <returns>The item with the specified ID</returns>
        /// <exception cref="ItemNotFoundException">Thrown if item is not found</exception>
        public T GetItemById(int id)
        {
            if (!_items.TryGetValue(id, out T? item))
            {
                throw new ItemNotFoundException($"Item with ID {id} not found in inventory.");
            }
            
            return item;
        }

        /// <summary>
        /// Removes an item from the inventory
        /// </summary>
        /// <param name="id">The ID of the item to remove</param>
        /// <exception cref="ItemNotFoundException">Thrown if item is not found</exception>
        public void RemoveItem(int id)
        {
            if (!_items.ContainsKey(id))
            {
                throw new ItemNotFoundException($"Item with ID {id} not found in inventory.");
            }
            
            _items.Remove(id);
        }

        /// <summary>
        /// Gets all items in the inventory
        /// </summary>
        /// <returns>List of all items</returns>
        public List<T> GetAllItems()
        {
            return _items.Values.ToList();
        }

        /// <summary>
        /// Updates the quantity of an item
        /// </summary>
        /// <param name="id">The item ID</param>
        /// <param name="newQuantity">The new quantity value</param>
        /// <exception cref="ItemNotFoundException">Thrown if item is not found</exception>
        /// <exception cref="InvalidQuantityException">Thrown if quantity is negative</exception>
        public void UpdateQuantity(int id, int newQuantity)
        {
            if (newQuantity < 0)
            {
                throw new InvalidQuantityException($"Quantity cannot be negative. Attempted to set quantity to {newQuantity}.");
            }

            if (!_items.TryGetValue(id, out T? item))
            {
                throw new ItemNotFoundException($"Item with ID {id} not found in inventory.");
            }

            item.Quantity = newQuantity;
        }
    }
}