using InventorySystem;
using InventorySystem.Models;

namespace InventorySystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Inventory Management System ===\n");

            // Create an instance of InventoryApp
            var inventoryApp = new InventoryApp();

            try
            {
                // Step 1: Call SeedSampleData()
                inventoryApp.SeedSampleData();

                // Step 2: Call SaveData() to persist to disk
                inventoryApp.SaveData();

                // Step 3: Clear memory and simulate a new session
                Console.WriteLine("Simulating new session - clearing memory...");
                inventoryApp.ClearInventory();
                inventoryApp.PrintAllItems(); // Should show empty inventory

                // Step 4: Call LoadData() to read from file
                inventoryApp.LoadData();

                // Step 5: Call PrintAllItems() to confirm data was recovered
                inventoryApp.PrintAllItems();

                // Additional demonstrations
                inventoryApp.DisplayInventoryStats();
                inventoryApp.DemonstrateImmutability();

                // Test error handling
                Console.WriteLine("=== Testing Error Handling ===\n");
                TestErrorHandling(inventoryApp);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error in main application: {ex.Message}");
            }

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }

        /// <summary>
        /// Demonstrates error handling scenarios
        /// </summary>
        /// <param name="app">The inventory application instance</param>
        static void TestErrorHandling(InventoryApp app)
        {
            Console.WriteLine("1. Testing duplicate ID addition...");
            try
            {
                var duplicateItem = new InventoryItem(1, "Duplicate Item", 10, DateTime.Now);
                app.Logger.Add(duplicateItem);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Caught expected exception: {ex.Message}");
            }
            Console.WriteLine();

            Console.WriteLine("2. Testing null item addition...");
            try
            {
                app.Logger.Add(null!);
            }
            catch (ArgumentNullException ex)
            {
                Console.WriteLine($"Caught expected exception: {ex.Message}");
            }
            Console.WriteLine();

            Console.WriteLine("3. Testing removal of non-existent item...");
            var removed = app.Logger.Remove(999);
            Console.WriteLine($"Item removed: {removed}");
            Console.WriteLine();

            Console.WriteLine("4. Creating test file with complex data...");
            CreateComplexTestFile();
            Console.WriteLine();
        }

        /// <summary>
        /// Creates a test file with more complex inventory data
        /// </summary>
        static void CreateComplexTestFile()
        {
            var testApp = new InventoryApp();
            
            // Add items with various dates and quantities
            var testItems = new[]
            {
                new InventoryItem(100, "Premium Headphones", 12, DateTime.Now.AddMonths(-2)),
                new InventoryItem(101, "Gaming Chair", 5, DateTime.Now.AddMonths(-1)),
                new InventoryItem(102, "Standing Desk", 8, DateTime.Now.AddDays(-2)),
                new InventoryItem(103, "Webcam HD", 25, DateTime.Now.AddDays(-5)),
                new InventoryItem(104, "Microphone USB", 18, DateTime.Now.AddHours(-12))
            };


            foreach (var item in testItems)
            {
                testApp.Logger.Add(item);
            }

            try
            {
                // Save to a different file
                var complexLogger = new InventorySystem.Services.InventoryLogger<InventoryItem>("complex_inventory.json");
                foreach (var item in testItems)
                {
                    complexLogger.Add(item);
                }
                complexLogger.SaveToFile();
                Console.WriteLine("Complex test file created successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating complex test file: {ex.Message}");
            }
        }
    }
}