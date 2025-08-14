using InventorySystem.Models;
using InventorySystem.Services;

namespace InventorySystem
{
    /// <summary>
    /// Main application class for the inventory system
    /// </summary>
    public class InventoryApp
    {
        private readonly InventoryLogger<InventoryItem> _logger;
        private readonly string _dataFilePath;

        public InventoryApp()
        {
            _dataFilePath = "inventory_data.json";
            _logger = new InventoryLogger<InventoryItem>(_dataFilePath);
        }

        /// <summary>
        /// Seeds the inventory with sample data
        /// </summary>
        public void SeedSampleData()
        {
            Console.WriteLine("Seeding sample inventory data...\n");

            try
            {
                var sampleItems = new[]
                {
                    new InventoryItem(1, "Wireless Mouse", 50, DateTime.Now.AddDays(-10)),
                    new InventoryItem(2, "USB Keyboard", 30, DateTime.Now.AddDays(-8)),
                    new InventoryItem(3, "Monitor Stand", 15, DateTime.Now.AddDays(-5)),
                    new InventoryItem(4, "HDMI Cable", 100, DateTime.Now.AddDays(-3)),
                    new InventoryItem(5, "Desk Lamp", 25, DateTime.Now.AddDays(-1))
                };

                foreach (var item in sampleItems)
                {
                    _logger.Add(item);
                }

                Console.WriteLine($"Successfully added {sampleItems.Length} items to inventory.\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error seeding data: {ex.Message}");
            }
        }

        /// <summary>
        /// Saves the current inventory data to file
        /// </summary>
        public void SaveData()
        {
            Console.WriteLine("Saving inventory data to file...");
            
            try
            {
                _logger.SaveToFile();
                Console.WriteLine("Data saved successfully.\n");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Error saving data: {ex.Message}\n");
            }
        }

        /// <summary>
        /// Loads inventory data from file
        /// </summary>
        public void LoadData()
        {
            Console.WriteLine("Loading inventory data from file...");
            
            try
            {
                _logger.LoadFromFile();
                Console.WriteLine("Data loaded successfully.\n");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Error loading data: {ex.Message}\n");
            }
        }

        /// <summary>
        /// Prints all items in the inventory
        /// </summary>
        public void PrintAllItems()
        {
            Console.WriteLine("=== Current Inventory Items ===");
            
            var items = _logger.GetAll();
            
            if (items.Count == 0)
            {
                Console.WriteLine("No items in inventory.");
                return;
            }

            foreach (var item in items.OrderBy(i => i.Id))
            {
                Console.WriteLine($"  - {item}");
            }
            
            Console.WriteLine($"\nTotal items: {items.Count}\n");
        }

        /// <summary>
        /// Demonstrates updating inventory items (creating new records)
        /// </summary>
        public void DemonstrateImmutability()
        {
            Console.WriteLine("=== Demonstrating Record Immutability ===");
            
            var originalItem = _logger.GetById(1);
            if (originalItem != null)
            {
                Console.WriteLine($"Original item: {originalItem}");
                
                // Create a new record with updated quantity
                var updatedItem = originalItem.WithQuantity(75);
                Console.WriteLine($"Updated item: {updatedItem}");
                
                // Verify original item is unchanged
                Console.WriteLine($"Original unchanged: {originalItem}");
                Console.WriteLine($"Are they equal? {originalItem.Equals(updatedItem)}");
                Console.WriteLine();
            }
        }

        /// <summary>
        /// Displays inventory statistics
        /// </summary>
        public void DisplayInventoryStats()
        {
            Console.WriteLine("=== Inventory Statistics ===");
            
            var items = _logger.GetAll();
            
            if (items.Count == 0)
            {
                Console.WriteLine("No items to analyze.");
                return;
            }

            var totalQuantity = items.Sum(i => i.Quantity);
            var averageQuantity = items.Average(i => i.Quantity);
            var newestItem = items.OrderByDescending(i => i.DateAdded).First();
            var oldestItem = items.OrderBy(i => i.DateAdded).First();

            Console.WriteLine($"Total items: {items.Count}");
            Console.WriteLine($"Total quantity: {totalQuantity}");
            Console.WriteLine($"Average quantity: {averageQuantity:F2}");
            Console.WriteLine($"Newest item: {newestItem.Name} (added {newestItem.DateAdded:yyyy-MM-dd})");
            Console.WriteLine($"Oldest item: {oldestItem.Name} (added {oldestItem.DateAdded:yyyy-MM-dd})");
            Console.WriteLine();
        }

        /// <summary>
        /// Clears the current inventory (for testing purposes)
        /// </summary>
        public void ClearInventory()
        {
            _logger.Clear();
        }

        /// <summary>
        /// Gets the inventory logger for external operations
        /// </summary>
        public InventoryLogger<InventoryItem> Logger => _logger;
    }
}