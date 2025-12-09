using WebApplication1.Models;

namespace WebApplication1.Data;

public static class DataSeeder
{
    public static void Seed(BankContext context)
    {
        // Vider la base de données avant de seed pour garantir des données fraîches
        context.Transactions.RemoveRange(context.Transactions);
        context.Accounts.RemoveRange(context.Accounts);
        context.SaveChanges();

        var today = DateTime.Today;
        var accounts = new List<Account>
        {
            new()
            {
                AccountNumber = "C0001",
                HolderName = "Amadou Diallo",
                Type = AccountType.Epargne,
                Status = AccountStatus.Bloque,
                CreatedAt = today.AddMonths(-18),
                UnblockDate = today.AddDays(30)
            },
            new()
            {
                AccountNumber = "C0002",
                HolderName = "Awa Ndiaye",
                Type = AccountType.Courant,
                Status = AccountStatus.Actif,
                CreatedAt = today.AddMonths(-14)
            },
            new()
            {
                AccountNumber = "C0003",
                HolderName = "Ibrahima Sow",
                Type = AccountType.Epargne,
                Status = AccountStatus.Actif,
                CreatedAt = today.AddMonths(-20)
            },
            new()
            {
                AccountNumber = "C0004",
                HolderName = "Fatou Diop",
                Type = AccountType.Courant,
                Status = AccountStatus.Actif,
                CreatedAt = today.AddMonths(-10)
            },
            new()
            {
                AccountNumber = "C0005",
                HolderName = "Moussa Ba",
                Type = AccountType.Epargne,
                Status = AccountStatus.Bloque,
                CreatedAt = today.AddMonths(-8),
                UnblockDate = today.AddDays(45)
            }
        };

        var random = new Random(1234);

        foreach (var account in accounts)
        {
            var startingBalance = (decimal)random.Next(300_000, 1_200_000);
            var drafts = new List<(TransactionRecord record, decimal signedAmount)>();

            for (var i = 0; i < 15; i++)
            {
                var isDeposit = random.NextDouble() > 0.45;
                var amount = (decimal)random.Next(50_000, 350_000);
                var signedAmount = isDeposit ? amount : -amount;

                drafts.Add((new TransactionRecord
                {
                    Date = today.AddDays(-random.Next(10, 400)),
                    Type = isDeposit ? TransactionType.Depot : TransactionType.Retrait,
                    Amount = amount,
                    Description = isDeposit ? "Virement salaire" : "Paiement"
                }, signedAmount));
            }

            var transactions = new List<TransactionRecord>();
            var runningBalance = startingBalance;

            foreach (var draft in drafts.OrderBy(d => d.record.Date))
            {
                runningBalance += draft.signedAmount;
                draft.record.BalanceAfter = runningBalance;
                transactions.Add(draft.record);
            }

            account.CurrentBalance = runningBalance;
            account.Transactions = transactions;
        }

        context.Accounts.AddRange(accounts);
        context.SaveChanges();
    }
}

