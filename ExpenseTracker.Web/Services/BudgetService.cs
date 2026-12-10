using ExpenseTracker.Data;
using ExpenseTracker.Models.Entities;
using ExpenseTracker.Models.ViewModels;
using ExpenseTracker.Web.Models.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Services;

public class BudgetService : IBudgetService
{
    private readonly AppDbContext _context;

    public BudgetService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<BudgetItemViewModel>> GetBudgetsWithUsageAsync(int month, int year)
    {
        var budgets = await _context.Budgets
            .Include(b => b.Category)
            .Where(b => b.Month == month && b.Year == year)
            .AsNoTracking()
            .ToListAsync();

        var monthlyExpenses = await _context.Transactions
            .Where(t => t.Date.Month == month
                     && t.Date.Year == year
                     && t.Category.Type == TransactionType.Expense)
            .GroupBy(t => t.CategoryId)
            .Select(g => new { CategoryId = g.Key, TotalSpent = g.Sum(t => t.Amount) })
            .ToDictionaryAsync(x => x.CategoryId, x => x.TotalSpent);

        return budgets.Select(b => new BudgetItemViewModel
        {
            Id = b.Id,
            CategoryName = b.Category.Name,
            Month = b.Month,
            Year = b.Year,
            MonthlyLimit = b.MonthlyLimit,
            SpentAmount = monthlyExpenses.GetValueOrDefault(b.CategoryId, 0)
        })
        .OrderByDescending(b => b.UsagePercentage)
        .ToList();
    }

    public async Task<BudgetCreateViewModel> PrepareCreateViewModelAsync()
    {
        var categories = await _context.Categories
            .Where(c => c.Type == TransactionType.Expense)
            .OrderBy(c => c.Name)
            .Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name
            })
            .ToListAsync();

        return new BudgetCreateViewModel
        {
            Month = DateTime.Today.Month,
            Year = DateTime.Today.Year,
            ExpenseCategories = categories
        };
    }

    public async Task CreateOrUpdateBudgetAsync(BudgetCreateViewModel model)
    {
        var existingBudget = await _context.Budgets
            .FirstOrDefaultAsync(b => b.CategoryId == model.CategoryId
                                   && b.Month == model.Month
                                   && b.Year == model.Year);

        if (existingBudget != null)
        {
            existingBudget.MonthlyLimit = model.MonthlyLimit;
        }
        else
        {
            var budget = new Budget
            {
                CategoryId = model.CategoryId,
                MonthlyLimit = model.MonthlyLimit,
                Month = model.Month,
                Year = model.Year
            };
            _context.Budgets.Add(budget);
        }

        await _context.SaveChangesAsync();
    }

    public async Task DeleteBudgetAsync(int id)
    {
        var budget = await _context.Budgets.FindAsync(id);
        if (budget != null)
        {
            _context.Budgets.Remove(budget);
            await _context.SaveChangesAsync();
        }
    }
}