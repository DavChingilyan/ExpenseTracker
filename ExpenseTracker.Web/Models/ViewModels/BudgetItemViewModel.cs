namespace ExpenseTracker.Models.ViewModels;

public class BudgetItemViewModel
{
    public int Id { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public int Month { get; set; }
    public int Year { get; set; }
    public decimal MonthlyLimit { get; set; }
    public decimal SpentAmount { get; set; }
    public decimal RemainingAmount => MonthlyLimit - SpentAmount;
    public double UsagePercentage => MonthlyLimit > 0
        ? Math.Round((double)(SpentAmount / MonthlyLimit) * 100, 1)
        : 0;
}