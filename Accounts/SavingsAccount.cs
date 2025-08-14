using FinanceManagement.Models;

namespace FinanceManagement.Accounts
{
    /// <summary>
    /// Sealed savings account class with specialized transaction handling
    /// </summary>
    public sealed class SavingsAccount : Account
    {
        public SavingsAccount(string accountNumber, decimal initialBalance) 
            : base(accountNumber, initialBalance)
        {
        }

        /// <summary>
        /// Overrides transaction application with insufficient funds check
        /// </summary>
        /// <param name="transaction">The transaction to apply</param>
        public override void ApplyTransaction(Transaction transaction)
        {
            if (transaction.Amount > Balance)
            {
                Console.WriteLine("Insufficient funds");
                return;
            }

            Balance -= transaction.Amount;
            Console.WriteLine($"SavingsAccount {AccountNumber}: Transaction of ${transaction.Amount:F2} applied. Updated balance: ${Balance:F2}");
        }
    }
}