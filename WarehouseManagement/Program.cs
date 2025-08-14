using WarehouseManagement;
using WarehouseManagement.Models;
using WarehouseManagement.Exceptions;

namespace WarehouseManagement
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Warehouse Inventory Management System ===\n");

            // Instantiate WarehouseManager
            var warehouseManager = new WarehouseManager();

            // Call SeedData()
            warehouseManager.SeedData();

            // Print all grocery items
            Console.WriteLine("=== All Grocery Items ===");
            warehouseManager.PrintAllItems(warehouseManager.Groceries);

            // Print all electronic items
            Console.WriteLine("=== All Electronic Items ===");
            warehouseManager.PrintAllItems(warehouseManager.Electronics);

            // Display inventory summary
            warehouseManager.DisplayInventorySummary();

            // Demonstrate exception handling
            Console.WriteLine("=== Testing Exception Handling ===\n");

            // Try to add a duplicate item
            Console.WriteLine("1. Attempting to add duplicate electronic item...");
            try
            {
                warehouseManager.Electronics.AddItem(new ElectronicItem(1, "Duplicate Laptop", 5, "HP", 12));
            }
            catch (DuplicateItemException ex)
            {
                Console.WriteLine($"Caught DuplicateItemException: {ex.Message}\n");
            }

            // Try to remove a non-existent item
            Console.WriteLine("2. Attempting to remove non-existent item...");
            warehouseManager.RemoveItemById(warehouseManager.Groceries, 999);
            Console.WriteLine();

            // Try to update with invalid quantity
            Console.WriteLine("3. Attempting to update with invalid (negative) quantity...");
            try
            {
                warehouseManager.Electronics.UpdateQuantity(1, -10);
            }
            catch (InvalidQuantityException ex)
            {
                Console.WriteLine($"Caught InvalidQuantityException: {ex.Message}\n");
            }

            // Demonstrate successful operations
            Console.WriteLine("=== Successful Operations ===\n");
            
            Console.WriteLine("4. Increasing stock for electronic item ID 2...");
            warehouseManager.IncreaseStock(warehouseManager.Electronics, 2, 25);
            Console.WriteLine();

            Console.WriteLine("5. Final inventory after operations:");
            Console.WriteLine("Electronics:");
            warehouseManager.PrintAllItems(warehouseManager.Electronics);

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}