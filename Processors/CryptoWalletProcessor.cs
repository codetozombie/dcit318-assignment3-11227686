using FinanceManagement.Interfaces;
using FinanceManagement.Models;

namespace FinanceManagement.Processors
{
    /// <summary>
    /// Processes transactions through cryptocurrency wallet
    /// </summary>
    public class CryptoWalletProcessor : ITransactionProcessor
    {
        public void Process(Transaction transaction)
        {
            Console.WriteLine($"Crypto Wallet: Processing ${transaction.Amount:F2} for {transaction.Category} category on {transaction.Date:yyyy-MM-dd}");
        }
    }
}