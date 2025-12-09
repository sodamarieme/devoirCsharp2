namespace WebApplication1.Models;

public enum AccountStatus
{
    Actif = 0,
    Bloque = 1
}

public enum AccountType
{
    Epargne = 0,
    Courant = 1
}

public class Account
{
    public int Id { get; set; }
    public string AccountNumber { get; set; } = string.Empty;
    public string HolderName { get; set; } = string.Empty;
    public AccountType Type { get; set; }
    public AccountStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UnblockDate { get; set; }
    public decimal CurrentBalance { get; set; }
    public ICollection<TransactionRecord> Transactions { get; set; } = new List<TransactionRecord>();
}

