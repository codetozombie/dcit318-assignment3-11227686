using FinanceManagement.Interfaces;
using FinanceManagement.Models;

namespace FinanceManagement.Processors
{
    /// <summary>
    /// Processes transactions through bank transfer
    /// </summary>
    public class BankTransferProcessor : ITransactionProcessor
    {
        public void Process(Transaction transaction)
        {
            Console.WriteLine($"Bank Transfer: Processing ${transaction.Amount:F2} for {transaction.Category} category on {transaction.Date:yyyy-MM-dd}");
        }
    }
}