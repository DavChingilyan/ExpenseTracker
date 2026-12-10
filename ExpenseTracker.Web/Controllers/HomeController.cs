using ExpenseTracker.Models.ViewModels;
using ExpenseTracker.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Controllers;

public class HomeController : Controller
{
    private readonly ITransactionService _transactionService;

    public HomeController(ITransactionService transactionService)
    {
        _transactionService = transactionService;
    }

    public async Task<IActionResult> Index()
    {
        if (!await _transactionService.IsAccountConfiguredAsync())
        {
            return RedirectToAction(nameof(Setup));
        }

        var dashboardData = await _transactionService.GetDashboardDataAsync();
        return View(dashboardData);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> QuickAddIncome(int categoryId, decimal amount, string? description)
    {
        if (categoryId > 0 && amount > 0)
        {
            await _transactionService.CreateTransactionAsync(new TransactionCreateViewModel
            {
                CategoryId = categoryId,
                Amount = amount,
                Date = DateTime.Today,
                Description = description
            });
            TempData["SuccessMessage"] = "Income added to your balance!";
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Setup()
    {
        var model = await _transactionService.GetAccountSettingAsync();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Setup(InitialBalanceViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await _transactionService.SaveInitialBalanceAsync(model);
        return RedirectToAction(nameof(Index));
    }
}