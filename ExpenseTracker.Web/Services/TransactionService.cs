using ExpenseTracker.Data;
using ExpenseTracker.Models.Entities;
using ExpenseTracker.Models.ViewModels;
using ExpenseTracker.Services;
using ExpenseTracker.Web.Models.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Web.Services;

public class TransactionService : ITransactionService
{
    private readonly AppDbContext _context;

    public TransactionService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardViewModel> GetDashboardDataAsync()
    {
        var transactions = await _context.Transactions
            .Include(t => t.Category)
            .AsNoTracking()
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
            TotalIncome = totalIncome,
            TotalExpense = totalExpense,
            RecentTransactions = recentTransactions,
            ExpensesByCategory = expensesByCategory
        };
    }

    public async Task<List<Transaction>> GetAllTransactionsAsync(int? categoryId = null)
    {
        var query = _context.Transactions
            .Include(t => t.Category)
            .AsNoTracking()
            .AsQueryable();

        if (categoryId.HasValue && categoryId.Value > 0)
        {
            query = query.Where(t => t.CategoryId == categoryId.Value);
        }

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
}
