using ExpenseTracker.Models.Entities;
using ExpenseTracker.Models.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ExpenseTracker.Services;

public interface ITransactionService
{
    Task<DashboardViewModel> GetDashboardDataAsync();
    Task<List<Transaction>> GetAllTransactionsAsync(int? categoryId = null, DateTime? fromDate = null, DateTime? toDate = null);
    Task<TransactionCreateViewModel> PrepareCreateViewModelAsync();
    Task<TransactionEditViewModel?> PrepareEditViewModelAsync(int id);
    Task CreateTransactionAsync(TransactionCreateViewModel model);
    Task UpdateTransactionAsync(TransactionEditViewModel model);
    Task DeleteTransactionAsync(int id);
    Task<IEnumerable<SelectListItem>> GetCategoriesSelectListAsync();
    Task<byte[]> ExportTransactionsToCsvAsync(int? categoryId = null, DateTime? fromDate = null, DateTime? toDate = null);
    Task<bool> IsAccountConfiguredAsync();
    Task<InitialBalanceViewModel> GetAccountSettingAsync();
    Task SaveInitialBalanceAsync(InitialBalanceViewModel model);
}