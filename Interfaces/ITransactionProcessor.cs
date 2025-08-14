using FinanceManagement.Models;

namespace FinanceManagement.Interfaces
{
    /// <summary>
    /// Interface for processing different types of transactions
    /// </summary>
    public interface ITransactionProcessor
    {
        void Process(Transaction transaction);
    }
}