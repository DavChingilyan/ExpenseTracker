using ExpenseTracker.Models.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ExpenseTracker.Models.ViewModels;

public class DashboardViewModel
{
    public decimal InitialBalance { get; set; }
    public string Currency { get; set; } = "AMD";
    public decimal TotalIncome { get; set; }
    public decimal TotalExpense { get; set; }
    public decimal Balance => InitialBalance + TotalIncome - TotalExpense;

    public double SavingsRate => TotalIncome > 0
        ? Math.Round((double)((TotalIncome - TotalExpense) / TotalIncome) * 100, 1)
        : 0;

    public List<Transaction> RecentTransactions { get; set; } = new();
    public List<CategorySummaryViewModel> ExpensesByCategory { get; set; } = new();
    public IEnumerable<SelectListItem> IncomeCategories { get; set; } = new List<SelectListItem>();
}

public class CategorySummaryViewModel
{
    public string CategoryName { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public double Percentage { get; set; }
}