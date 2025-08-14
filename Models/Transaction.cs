namespace FinanceManagement.Models
{
    /// <summary>
    /// Represents a financial transaction with immutable properties
    /// </summary>
    public record Transaction(
        int Id,
        DateTime Date,
        decimal Amount,
        string Category
    );
}