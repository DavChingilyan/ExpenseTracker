using ExpenseTracker.Models.ViewModels;
using ExpenseTracker.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Controllers;

public class BudgetsController : Controller
{
    private readonly IBudgetService _budgetService;

    public BudgetsController(IBudgetService budgetService)
    {
        _budgetService = budgetService;
    }

    // GET: /Budgets
    public async Task<IActionResult> Index(int? month, int? year)
    {
        int selectedMonth = month ?? DateTime.Today.Month;
        int selectedYear = year ?? DateTime.Today.Year;

        ViewBag.SelectedMonth = selectedMonth;
        ViewBag.SelectedYear = selectedYear;

        var budgets = await _budgetService.GetBudgetsWithUsageAsync(selectedMonth, selectedYear);
        return View(budgets);
    }

    // GET: /Budgets/Create
    public async Task<IActionResult> Create()
    {
        var viewModel = await _budgetService.PrepareCreateViewModelAsync();
        return View(viewModel);
    }

    // POST: /Budgets/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BudgetCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var prepared = await _budgetService.PrepareCreateViewModelAsync();
            model.ExpenseCategories = prepared.ExpenseCategories;
            return View(model);
        }

        await _budgetService.CreateOrUpdateBudgetAsync(model);
        return RedirectToAction(nameof(Index), new { month = model.Month, year = model.Year });
    }

    // POST: /Budgets/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _budgetService.DeleteBudgetAsync(id);
        return RedirectToAction(nameof(Index));
    }
}