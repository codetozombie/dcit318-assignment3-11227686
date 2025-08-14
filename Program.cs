using FinanceManagement;
using HealthcareSystem;
using WarehouseManagement;
using GradingSystem;

Console.WriteLine("=== Multi-System Application Launcher ===\n");
Console.WriteLine("Choose a system to run:");
Console.WriteLine("1. Finance Management System");
Console.WriteLine("2. Healthcare Management System");
Console.WriteLine("3. Warehouse Inventory Management System");
Console.WriteLine("4. School Grading System");
Console.WriteLine("5. Run All Systems");
Console.Write("\nEnter your choice (1-5): ");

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
        RunGradingSystem();
        break;
    case "5":
        Console.Clear();
        RunFinanceSystem();
        Console.WriteLine("\n" + new string('=', 60) + "\n");
        RunHealthcareSystem();
        Console.WriteLine("\n" + new string('=', 60) + "\n");
        RunWarehouseSystem();
        Console.WriteLine("\n" + new string('=', 60) + "\n");
        RunGradingSystem();
        break;
    default:
        Console.WriteLine("Invalid choice. Running Grading System by default...");
        Console.Clear();
        RunGradingSystem();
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

static void RunGradingSystem()
{
    var gradingApp = new GradingSystem.GradingApp();

    Console.WriteLine("=== School Grading System ===\n");

    // Define file paths
    string inputFilePath = "students_input.txt";
    string outputFilePath = "grade_report.txt";

    // Create a sample input file for demonstration
    Console.WriteLine("Creating sample input file...");
    gradingApp.CreateSampleInputFile(inputFilePath);
    Console.WriteLine();

    // Run the grading system
    gradingApp.Run(inputFilePath, outputFilePath);

    Console.WriteLine("\n=== Testing Exception Handling ===\n");

    // Test with missing file
    Console.WriteLine("1. Testing with non-existent file...");
    gradingApp.Run("non_existent_file.txt", "test_output.txt");
    Console.WriteLine();

    // Test invalid score format
    Console.WriteLine("2. Testing with invalid score format...");
    try
    {
        using (var writer = new StreamWriter("invalid_score.txt"))
        {
            writer.WriteLine("101, Alice Smith, ABC");
            writer.WriteLine("102, Bob Johnson, 85");
        }
        gradingApp.Run("invalid_score.txt", "test_output2.txt");
    }
    catch
    {
        // Exception already handled in gradingApp.Run
    }
    Console.WriteLine();

    // Test missing fields
    Console.WriteLine("3. Testing with missing fields...");
    try
    {
        using (var writer = new StreamWriter("missing_fields.txt"))
        {
            writer.WriteLine("101, Alice Smith");
            writer.WriteLine("102, Bob Johnson, 85");
        }
        gradingApp.Run("missing_fields.txt", "test_output3.txt");
    }
    catch
    {
        // Exception already handled in gradingApp.Run
    }
}

Console.WriteLine("\nPress any key to exit...");
Console.ReadKey();