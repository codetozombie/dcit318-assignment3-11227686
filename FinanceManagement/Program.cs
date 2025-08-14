using FinanceManagement;

namespace FinanceManagement
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Finance Management System Launcher ===\n");

            var financeApp = new FinanceApp();
            financeApp.Run();

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}