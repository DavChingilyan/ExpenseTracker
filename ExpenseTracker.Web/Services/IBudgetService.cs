using ExpenseTracker.Models.ViewModels;

namespace ExpenseTracker.Services;

public interface IBudgetService
{
    Task<List<BudgetItemViewModel>> GetBudgetsWithUsageAsync(int month, int year);
    Task<BudgetCreateViewModel> PrepareCreateViewModelAsync();
    Task CreateOrUpdateBudgetAsync(BudgetCreateViewModel model);
    Task DeleteBudgetAsync(int id);
}
