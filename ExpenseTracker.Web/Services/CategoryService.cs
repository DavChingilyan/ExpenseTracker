using ExpenseTracker.Data;
using ExpenseTracker.Models.Entities;
using ExpenseTracker.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Services;

public class CategoryService : ICategoryService
{
    private readonly AppDbContext _context;

    public CategoryService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Category>> GetAllCategoriesAsync()
    {
        return await _context.Categories
            .AsNoTracking()
            .OrderBy(c => c.Type)
            .ThenBy(c => c.Name)
            .ToListAsync();
    }

    public async Task<(bool Success, string? ErrorMessage)> CreateCategoryAsync(CategoryCreateViewModel model)
    {
        var normalizedName = model.Name.Trim();

        bool exists = await _context.Categories
            .AnyAsync(c => c.Name.ToLower() == normalizedName.ToLower() && c.Type == model.Type);

        if (exists)
        {
            return (false, "A category with this name and type already exists.");
        }

        var category = new Category
        {
            Name = normalizedName,
            Type = model.Type
        };

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Success, string? ErrorMessage)> DeleteCategoryAsync(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null)
        {
            return (false, "Category not found.");
        }

        bool isUsed = await _context.Transactions.AnyAsync(t => t.CategoryId == id)
                   || await _context.Budgets.AnyAsync(b => b.CategoryId == id);

        if (isUsed)
        {
            return (false, "Cannot delete this category because it is used in existing transactions or budgets.");
        }

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();
        return (true, null);
    }
}