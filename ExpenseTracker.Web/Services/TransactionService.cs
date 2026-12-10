using ExpenseTracker.Data;
using ExpenseTracker.Models.Entities;
using ExpenseTracker.Web.Models.Enums;
using ExpenseTracker.Models.ViewModels;
using ExpenseTracker.Web.Models.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Text;

namespace ExpenseTracker.Services;

public class TransactionService : ITransactionService
{
    private readonly AppDbContext _context;

    public TransactionService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardViewModel> GetDashboardDataAsync()
    {
        var account = await _context.AccountSettings
            .AsNoTracking()
            .FirstOrDefaultAsync();

        var transactions = await _context.Transactions
            .Include(t => t.Category)
            .AsNoTracking()
            .ToListAsync();

        var incomeCategories = await _context.Categories
            .Where(c => c.Type == TransactionType.Income)
            .OrderBy(c => c.Name)
            .Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name
            })
            .ToListAsync();

        var totalIncome = transactions
            .Where(t => t.Category.Type == TransactionType.Income)
            .Sum(t => t.Amount);

        var totalExpense = transactions
            .Where(t => t.Category.Type == TransactionType.Expense)
            .Sum(t => t.Amount);

        var expensesByCategory = transactions
            .Where(t => t.Category.Type == TransactionType.Expense)
            .GroupBy(t => t.Category.Name)
            .Select(g => new CategorySummaryViewModel
            {
                CategoryName = g.Key,
                TotalAmount = g.Sum(t => t.Amount),
                Percentage = totalExpense > 0
                    ? Math.Round((double)(g.Sum(t => t.Amount) / totalExpense) * 100, 1)
                    : 0
            })
            .OrderByDescending(c => c.TotalAmount)
            .ToList();

        var recentTransactions = transactions
            .OrderByDescending(t => t.Date)
            .ThenByDescending(t => t.Id)
            .Take(5)
            .ToList();

        return new DashboardViewModel
        {
            InitialBalance = account?.InitialBalance ?? 0,
            Currency = account?.Currency ?? "AMD",
            TotalIncome = totalIncome,
            TotalExpense = totalExpense,
            RecentTransactions = recentTransactions,
            ExpensesByCategory = expensesByCategory,
            IncomeCategories = incomeCategories
        };
    }

    public async Task<List<Transaction>> GetAllTransactionsAsync(int? categoryId = null, DateTime? fromDate = null, DateTime? toDate = null)
    {
        var query = _context.Transactions
            .Include(t => t.Category)
            .AsNoTracking()
            .AsQueryable();

        if (categoryId.HasValue && categoryId.Value > 0)
            query = query.Where(t => t.CategoryId == categoryId.Value);

        if (fromDate.HasValue)
            query = query.Where(t => t.Date.Date >= fromDate.Value.Date);

        if (toDate.HasValue)
            query = query.Where(t => t.Date.Date <= toDate.Value.Date);

        return await query
            .OrderByDescending(t => t.Date)
            .ThenByDescending(t => t.Id)
            .ToListAsync();
    }

    public async Task<TransactionCreateViewModel> PrepareCreateViewModelAsync()
    {
        return new TransactionCreateViewModel
        {
            Date = DateTime.Today,
            Categories = await GetCategoriesSelectListAsync()
        };
    }

    public async Task<TransactionEditViewModel?> PrepareEditViewModelAsync(int id)
    {
        var transaction = await _context.Transactions.FindAsync(id);
        if (transaction == null) return null;

        return new TransactionEditViewModel
        {
            Id = transaction.Id,
            Amount = transaction.Amount,
            Description = transaction.Description,
            Date = transaction.Date,
            CategoryId = transaction.CategoryId,
            Categories = await GetCategoriesSelectListAsync()
        };
    }

    public async Task CreateTransactionAsync(TransactionCreateViewModel model)
    {
        var transaction = new Transaction
        {
            Amount = model.Amount,
            Description = model.Description,
            Date = model.Date,
            CategoryId = model.CategoryId
        };

        _context.Transactions.Add(transaction);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateTransactionAsync(TransactionEditViewModel model)
    {
        var transaction = await _context.Transactions.FindAsync(model.Id);
        if (transaction == null) return;

        transaction.Amount = model.Amount;
        transaction.Description = model.Description;
        transaction.Date = model.Date;
        transaction.CategoryId = model.CategoryId;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteTransactionAsync(int id)
    {
        var transaction = await _context.Transactions.FindAsync(id);
        if (transaction != null)
        {
            _context.Transactions.Remove(transaction);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<SelectListItem>> GetCategoriesSelectListAsync()
    {
        return await _context.Categories
            .AsNoTracking()
            .OrderBy(c => c.Type)
            .ThenBy(c => c.Name)
            .Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = $"{c.Name} ({c.Type})"
            })
            .ToListAsync();
    }

    public async Task<byte[]> ExportTransactionsToCsvAsync(int? categoryId = null, DateTime? fromDate = null, DateTime? toDate = null)
    {
        var transactions = await GetAllTransactionsAsync(categoryId, fromDate, toDate);
        var sb = new StringBuilder();
        sb.AppendLine("Date,Category,Type,Amount,Description");

        foreach (var t in transactions)
        {
            var desc = (t.Description ?? "").Replace("\"", "\"\"");
            sb.AppendLine($"{t.Date:yyyy-MM-dd},\"{t.Category.Name}\",{t.Category.Type},{t.Amount.ToString(CultureInfo.InvariantCulture)},\"{desc}\"");
        }

        return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
    }

    public async Task<bool> IsAccountConfiguredAsync()
    {
        return await _context.AccountSettings.AnyAsync(a => a.IsConfigured);
    }

    public async Task<InitialBalanceViewModel> GetAccountSettingAsync()
    {
        var account = await _context.AccountSettings.AsNoTracking().FirstOrDefaultAsync();
        return new InitialBalanceViewModel
        {
            InitialBalance = account?.InitialBalance ?? 0,
            Currency = account?.Currency ?? "AMD"
        };
    }

    public async Task SaveInitialBalanceAsync(InitialBalanceViewModel model)
    {
        var account = await _context.AccountSettings.FirstOrDefaultAsync();
        if (account == null)
        {
            account = new AccountSetting
            {
                InitialBalance = model.InitialBalance,
                Currency = model.Currency,
                IsConfigured = true
            };
            _context.AccountSettings.Add(account);
        }
        else
        {
            account.InitialBalance = model.InitialBalance;
            account.Currency = model.Currency;
            account.IsConfigured = true;
        }

        await _context.SaveChangesAsync();
    }
}