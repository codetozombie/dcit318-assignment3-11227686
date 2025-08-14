using WarehouseManagement.Models;
using WarehouseManagement.Repository;
using WarehouseManagement.Interfaces;
using WarehouseManagement.Exceptions;

namespace WarehouseManagement
{
    /// <summary>
    /// Main warehouse manager class that coordinates inventory operations
    /// </summary>
    public class WarehouseManager
    {
        private readonly InventoryRepository<ElectronicItem> _electronics;
        private readonly InventoryRepository<GroceryItem> _groceries;

        public WarehouseManager()
        {
            _electronics = new InventoryRepository<ElectronicItem>();
            _groceries = new InventoryRepository<GroceryItem>();
        }

        /// <summary>
        /// Seeds the inventory with sample data
        /// </summary>
        public void SeedData()
        {
            Console.WriteLine("Seeding warehouse inventory data...\n");

            try
            {
                // Add sample electronic items
                _electronics.AddItem(new ElectronicItem(1, "Laptop", 15, "Dell", 24));
                _electronics.AddItem(new ElectronicItem(2, "Smartphone", 50, "Samsung", 12));
                _electronics.AddItem(new ElectronicItem(3, "Tablet", 25, "Apple", 12));

                Console.WriteLine("Added 3 electronic items to inventory.");

                // Add sample grocery items
                _groceries.AddItem(new GroceryItem(101, "Milk", 100, DateTime.Now.AddDays(7)));
                _groceries.AddItem(new GroceryItem(102, "Bread", 75, DateTime.Now.AddDays(3)));
                _groceries.AddItem(new GroceryItem(103, "Eggs", 200, DateTime.Now.AddDays(14)));

                Console.WriteLine("Added 3 grocery items to inventory.\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during data seeding: {ex.Message}");
            }
        }

        /// <summary>
        /// Prints all items in a repository
        /// </summary>
        /// <typeparam name="T">Type of inventory item</typeparam>
        /// <param name="repo">The repository to print items from</param>
        public void PrintAllItems<T>(InventoryRepository<T> repo) where T : IInventoryItem
        {
            try
            {
                var items = repo.GetAllItems();
                
                if (items.Count == 0)
                {
                    Console.WriteLine("No items found in inventory.");
                    return;
                }

                foreach (var item in items)
                {
                    Console.WriteLine($"  - {item}");
                }
                Console.WriteLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error printing items: {ex.Message}");
            }
        }

        /// <summary>
        /// Increases the stock quantity of an item
        /// </summary>
        /// <typeparam name="T">Type of inventory item</typeparam>
        /// <param name="repo">The repository containing the item</param>
        /// <param name="id">The item ID</param>
        /// <param name="quantity">The quantity to add</param>
        public void IncreaseStock<T>(InventoryRepository<T> repo, int id, int quantity) where T : IInventoryItem
        {
            try
            {
                var item = repo.GetItemById(id);
                var newQuantity = item.Quantity + quantity;
                repo.UpdateQuantity(id, newQuantity);
                Console.WriteLine($"Successfully increased stock for item {id}. New quantity: {newQuantity}");
            }
            catch (ItemNotFoundException ex)
            {
                Console.WriteLine($"Error increasing stock: {ex.Message}");
            }
            catch (InvalidQuantityException ex)
            {
                Console.WriteLine($"Error increasing stock: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error increasing stock: {ex.Message}");
            }
        }

        /// <summary>
        /// Removes an item from the repository
        /// </summary>
        /// <typeparam name="T">Type of inventory item</typeparam>
        /// <param name="repo">The repository to remove from</param>
        /// <param name="id">The item ID to remove</param>
        public void RemoveItemById<T>(InventoryRepository<T> repo, int id) where T : IInventoryItem
        {
            try
            {
                repo.RemoveItem(id);
                Console.WriteLine($"Successfully removed item with ID {id} from inventory.");
            }
            catch (ItemNotFoundException ex)
            {
                Console.WriteLine($"Error removing item: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error removing item: {ex.Message}");
            }
        }

        /// <summary>
        /// Gets the electronics repository for external operations
        /// </summary>
        public InventoryRepository<ElectronicItem> Electronics => _electronics;

        /// <summary>
        /// Gets the groceries repository for external operations
        /// </summary>
        public InventoryRepository<GroceryItem> Groceries => _groceries;

        /// <summary>
        /// Displays a summary of the warehouse inventory
        /// </summary>
        public void DisplayInventorySummary()
        {
            Console.WriteLine("=== Warehouse Inventory Summary ===");
            Console.WriteLine($"Total Electronic Items: {_electronics.GetAllItems().Count}");
            Console.WriteLine($"Total Grocery Items: {_groceries.GetAllItems().Count}");
            
            var totalElectronicStock = _electronics.GetAllItems().Sum(e => e.Quantity);
            var totalGroceryStock = _groceries.GetAllItems().Sum(g => g.Quantity);
            
            Console.WriteLine($"Total Electronic Stock: {totalElectronicStock} units");
            Console.WriteLine($"Total Grocery Stock: {totalGroceryStock} units");
            Console.WriteLine();
        }
    }
}