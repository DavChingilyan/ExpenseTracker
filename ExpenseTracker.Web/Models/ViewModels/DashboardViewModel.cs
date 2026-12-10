using ExpenseTracker.Models.Entities;

namespace ExpenseTracker.Models.ViewModels;

public class DashboardViewModel
{
    public decimal TotalIncome { get; set; }
    public decimal TotalExpense { get; set; }
    public decimal Balance => TotalIncome - TotalExpense;

    public List<Transaction> RecentTransactions { get; set; } = new();
    public List<CategorySummaryViewModel> ExpensesByCategory { get; set; } = new();
}

public class CategorySummaryViewModel
{
    public string CategoryName { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public double Percentage { get; set; }
}