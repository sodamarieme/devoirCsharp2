namespace WebApplication1.Models;

public class AccountDetailViewModel
{
    public string? QueryAccountNumber { get; set; }
    public Account? Account { get; set; }
    public IReadOnlyList<TransactionRecord> Transactions { get; set; } = Array.Empty<TransactionRecord>();
    public TransactionType? FilterType { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 5;
    public int TotalPages { get; set; }
    public decimal TotalDeposits { get; set; }
    public decimal TotalWithdrawals { get; set; }
    public int TransactionCount { get; set; }
    public DateTime? LastTransactionDate { get; set; }
    public string? Error { get; set; }
}

