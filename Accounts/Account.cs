using FinanceManagement.Models;

namespace FinanceManagement.Accounts
{
    /// <summary>
    /// Base class for all account types
    /// </summary>
    public class Account
    {
        public string AccountNumber { get; }
        public decimal Balance { get; protected set; }

        public Account(string accountNumber, decimal initialBalance)
        {
            AccountNumber = accountNumber;
            Balance = initialBalance;
        }

        /// <summary>
        /// Applies a transaction to the account by deducting the amount from balance
        /// </summary>
        /// <param name="transaction">The transaction to apply</param>
        public virtual void ApplyTransaction(Transaction transaction)
        {
            Balance -= transaction.Amount;
            Console.WriteLine($"Transaction applied to Account {AccountNumber}. New balance: ${Balance:F2}");
        }
    }
}