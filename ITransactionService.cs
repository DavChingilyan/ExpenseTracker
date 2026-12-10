using ExpenseTracker.Models.Entities;
using ExpenseTracker.Models.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ExpenseTracker.Services;

public interface ITransactionService
{
    Task<DashboardViewModel> GetDashboardDataAsync();
    Task<List<Transaction>> GetAllTransactionsAsync(int? categoryId = null);
    Task<TransactionCreateViewModel> PrepareCreateViewModelAsync();
    Task CreateTransactionAsync(TransactionCreateViewModel model);
    Task DeleteTransactionAsync(int id);
    Task<IEnumerable<SelectListItem>> GetCategoriesSelectListAsync();
}