using ExpenseTracker.Models.Entities;
using ExpenseTracker.Models.ViewModels;

namespace ExpenseTracker.Services;

public interface ICategoryService
{
    Task<List<Category>> GetAllCategoriesAsync();
    Task<(bool Success, string? ErrorMessage)> CreateCategoryAsync(CategoryCreateViewModel model);
    Task<(bool Success, string? ErrorMessage)> DeleteCategoryAsync(int id);
}
