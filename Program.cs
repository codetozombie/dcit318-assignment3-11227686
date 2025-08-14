using FinanceManagement;
using HealthcareSystem;
using WarehouseManagement;

Console.WriteLine("=== Multi-System Application Launcher ===\n");
Console.WriteLine("Choose a system to run:");
Console.WriteLine("1. Finance Management System");
Console.WriteLine("2. Healthcare Management System");
Console.WriteLine("3. Warehouse Inventory Management System");
Console.WriteLine("4. Run All Systems");
Console.Write("\nEnter your choice (1-4): ");

var choice = Console.ReadLine();

switch (choice)
{
    case "1":
        Console.Clear();
        RunFinanceSystem();
        break;
    case "2":
        Console.Clear();
        RunHealthcareSystem();
        break;
    case "3":
        Console.Clear();
        RunWarehouseSystem();
        break;
    case "4":
        Console.Clear();
        RunFinanceSystem();
        Console.WriteLine("\n" + new string('=', 60) + "\n");
        RunHealthcareSystem();
        Console.WriteLine("\n" + new string('=', 60) + "\n");
        RunWarehouseSystem();
        break;
    default:
        Console.WriteLine("Invalid choice. Running Warehouse System by default...");
        Console.Clear();
        RunWarehouseSystem();
        break;
}

static void RunFinanceSystem()
{
    var financeApp = new FinanceManagement.FinanceApp();
    financeApp.Run();
}

static void RunHealthcareSystem()
{
    var healthSystem = new HealthcareSystem.HealthSystemApp();

    Console.WriteLine("=== Healthcare Management System ===\n");

    healthSystem.SeedData();
    healthSystem.BuildPrescriptionMap();
    healthSystem.PrintAllPatients();
    healthSystem.DisplaySystemSummary();

    Console.WriteLine("Displaying prescriptions for individual patients:\n");

    healthSystem.PrintPrescriptionsForPatient(1);
    healthSystem.PrintPrescriptionsForPatient(2);
    healthSystem.PrintPrescriptionsForPatient(3);
    healthSystem.PrintPrescriptionsForPatient(999);
}

static void RunWarehouseSystem()
{
    var warehouseManager = new WarehouseManagement.WarehouseManager();

    Console.WriteLine("=== Warehouse Inventory Management System ===\n");

    warehouseManager.SeedData();

    Console.WriteLine("=== All Grocery Items ===");
    warehouseManager.PrintAllItems(warehouseManager.Groceries);

    Console.WriteLine("=== All Electronic Items ===");
    warehouseManager.PrintAllItems(warehouseManager.Electronics);

    warehouseManager.DisplayInventorySummary();

    Console.WriteLine("=== Testing Exception Handling ===\n");

    Console.WriteLine("1. Attempting to add duplicate electronic item...");
    try
    {
        warehouseManager.Electronics.AddItem(new WarehouseManagement.Models.ElectronicItem(1, "Duplicate Laptop", 5, "HP", 12));
    }
    catch (WarehouseManagement.Exceptions.DuplicateItemException ex)
    {
        Console.WriteLine($"Caught DuplicateItemException: {ex.Message}\n");
    }

    Console.WriteLine("2. Attempting to remove non-existent item...");
    warehouseManager.RemoveItemById(warehouseManager.Groceries, 999);
    Console.WriteLine();

    Console.WriteLine("3. Attempting to update with invalid quantity...");
    try
    {
        warehouseManager.Electronics.UpdateQuantity(1, -10);
    }
    catch (WarehouseManagement.Exceptions.InvalidQuantityException ex)
    {
        Console.WriteLine($"Caught InvalidQuantityException: {ex.Message}\n");
    }

    Console.WriteLine("4. Increasing stock for electronic item ID 2...");
    warehouseManager.IncreaseStock(warehouseManager.Electronics, 2, 25);
}

Console.WriteLine("\nPress any key to exit...");
Console.ReadKey();