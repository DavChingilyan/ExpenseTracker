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
        var dashboardData = await _transactionService.GetDashboardDataAsync();
        return View(dashboardData);
    }
}
