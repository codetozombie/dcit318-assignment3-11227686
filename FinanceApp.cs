using FinanceManagement.Models;
using FinanceManagement.Accounts;
using FinanceManagement.Processors;
using FinanceManagement.Interfaces;

namespace FinanceManagement
{
    /// <summary>
    /// Main application class that orchestrates the finance management system
    /// </summary>
    public class FinanceApp
    {
        private readonly List<Transaction> _transactions;

        public FinanceApp()
        {
            _transactions = new List<Transaction>();
        }

        /// <summary>
        /// Runs the finance management simulation
        /// </summary>
        public void Run()
        {
            Console.WriteLine("=== Finance Management System ===\n");

            // Create a SavingsAccount with initial balance
            var savingsAccount = new SavingsAccount("SAV-001", 1000m);
            Console.WriteLine($"Created Savings Account: {savingsAccount.AccountNumber} with initial balance: ${savingsAccount.Balance:F2}\n");

            // Create three sample transactions
            var transaction1 = new Transaction(1, DateTime.Now.AddDays(-2), 150.75m, "Groceries");
            var transaction2 = new Transaction(2, DateTime.Now.AddDays(-1), 89.50m, "Utilities");
            var transaction3 = new Transaction(3, DateTime.Now, 45.25m, "Entertainment");

            // Create processors
            var mobileMoneyProcessor = new MobileMoneyProcessor();
            var bankTransferProcessor = new BankTransferProcessor();
            var cryptoWalletProcessor = new CryptoWalletProcessor();

            // Process transactions using different processors
            Console.WriteLine("Processing Transactions:\n");

            Console.WriteLine("Transaction 1:");
            mobileMoneyProcessor.Process(transaction1);
            savingsAccount.ApplyTransaction(transaction1);
            _transactions.Add(transaction1);
            Console.WriteLine();

            Console.WriteLine("Transaction 2:");
            bankTransferProcessor.Process(transaction2);
            savingsAccount.ApplyTransaction(transaction2);
            _transactions.Add(transaction2);
            Console.WriteLine();

            Console.WriteLine("Transaction 3:");
            cryptoWalletProcessor.Process(transaction3);
            savingsAccount.ApplyTransaction(transaction3);
            _transactions.Add(transaction3);
            Console.WriteLine();

            // Display transaction summary
            Console.WriteLine("=== Transaction Summary ===");
            Console.WriteLine($"Total transactions processed: {_transactions.Count}");
            Console.WriteLine($"Final account balance: ${savingsAccount.Balance:F2}");
            
            var totalTransactionAmount = _transactions.Sum(t => t.Amount);
            Console.WriteLine($"Total transaction amount: ${totalTransactionAmount:F2}");

            Console.WriteLine("\nTransaction Details:");
            foreach (var transaction in _transactions)
            {
                Console.WriteLine($"ID: {transaction.Id}, Date: {transaction.Date:yyyy-MM-dd}, Amount: ${transaction.Amount:F2}, Category: {transaction.Category}");
            }
        }
    }
}