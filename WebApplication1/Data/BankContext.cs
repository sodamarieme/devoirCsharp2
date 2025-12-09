using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Data;

public class BankContext(DbContextOptions<BankContext> options) : DbContext(options)
{
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<TransactionRecord> Transactions => Set<TransactionRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>()
            .HasIndex(a => a.AccountNumber)
            .IsUnique();

        modelBuilder.Entity<Account>()
            .Property(a => a.CurrentBalance)
            .HasPrecision(18, 2);

        modelBuilder.Entity<TransactionRecord>()
            .Property(t => t.Amount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<TransactionRecord>()
            .Property(t => t.BalanceAfter)
            .HasPrecision(18, 2);

        modelBuilder.Entity<TransactionRecord>()
            .HasOne(t => t.Account)
            .WithMany(a => a.Transactions)
            .HasForeignKey(t => t.AccountId);
    }
}

