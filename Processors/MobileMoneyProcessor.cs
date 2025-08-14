using FinanceManagement.Interfaces;
using FinanceManagement.Models;

namespace FinanceManagement.Processors
{
    /// <summary>
    /// Processes transactions through mobile money services
    /// </summary>
    public class MobileMoneyProcessor : ITransactionProcessor
    {
        public void Process(Transaction transaction)
        {
            Console.WriteLine($"Mobile Money: Processing ${transaction.Amount:F2} for {transaction.Category} category on {transaction.Date:yyyy-MM-dd}");
        }
    }
}