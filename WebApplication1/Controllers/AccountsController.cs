using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

public class AccountsController : Controller
{
    private readonly BankContext _context;
    private const int DefaultPageSize = 5;

    public AccountsController(BankContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? accountNumber, int page = 1, TransactionType? filterType = null)
    {
        var viewModel = new AccountDetailViewModel
        {
            QueryAccountNumber = accountNumber,
            Page = page < 1 ? 1 : page,
            PageSize = DefaultPageSize,
            FilterType = filterType
        };

        if (string.IsNullOrWhiteSpace(accountNumber))
        {
            return View(viewModel);
        }

        var normalized = accountNumber.Trim().ToUpperInvariant();
        var account = await _context.Accounts
            .Include(a => a.Transactions)
            .FirstOrDefaultAsync(a => a.AccountNumber.ToUpper() == normalized);

        if (account is null)
        {
            viewModel.Error = "Compte introuvable, merci de vérifier le numéro saisi.";
            return View(viewModel);
        }

        var transactionsQuery = _context.Transactions
            .Where(t => t.AccountId == account.Id);

        if (filterType.HasValue)
        {
            transactionsQuery = transactionsQuery.Where(t => t.Type == filterType.Value);
        }

        var orderedQuery = transactionsQuery.OrderByDescending(t => t.Date);

        var totalCount = await orderedQuery.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)viewModel.PageSize));
        viewModel.Page = Math.Min(Math.Max(1, viewModel.Page), totalPages);
        viewModel.TotalPages = totalPages;

        var skip = (viewModel.Page - 1) * viewModel.PageSize;
        var transactions = await orderedQuery.Skip(skip).Take(viewModel.PageSize).ToListAsync();

        viewModel.Account = account;
        viewModel.Transactions = transactions;
        viewModel.TransactionCount = account.Transactions.Count;
        viewModel.TotalDeposits = account.Transactions
            .Where(t => t.Type == TransactionType.Depot)
            .Sum(t => t.Amount);
        viewModel.TotalWithdrawals = account.Transactions
            .Where(t => t.Type == TransactionType.Retrait)
            .Sum(t => t.Amount);
        viewModel.LastTransactionDate = account.Transactions.Max(t => (DateTime?)t.Date);

        var latestBalance = account.Transactions
            .OrderBy(t => t.Date)
            .LastOrDefault()
            ?.BalanceAfter;

        if (latestBalance.HasValue)
        {
            account.CurrentBalance = latestBalance.Value;
        }

        return View(viewModel);
    }
}

