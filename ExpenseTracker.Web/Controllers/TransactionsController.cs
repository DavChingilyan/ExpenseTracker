using ExpenseTracker.Models.ViewModels;
using ExpenseTracker.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Controllers;

public class TransactionsController : Controller
{
    private readonly ITransactionService _transactionService;

    public TransactionsController(ITransactionService transactionService)
    {
        _transactionService = transactionService;
    }

    public async Task<IActionResult> Index(int? categoryId, DateTime? fromDate, DateTime? toDate)
    {
        var transactions = await _transactionService.GetAllTransactionsAsync(categoryId, fromDate, toDate);
        ViewBag.Categories = await _transactionService.GetCategoriesSelectListAsync();
        ViewBag.SelectedCategoryId = categoryId;
        ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd");
        ViewBag.ToDate = toDate?.ToString("yyyy-MM-dd");
        return View(transactions);
    }

    public async Task<IActionResult> Create()
    {
        var viewModel = await _transactionService.PrepareCreateViewModelAsync();
        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TransactionCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.Categories = await _transactionService.GetCategoriesSelectListAsync();
            return View(model);
        }

        await _transactionService.CreateTransactionAsync(model);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var viewModel = await _transactionService.PrepareEditViewModelAsync(id);
        if (viewModel == null) return NotFound();
        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(TransactionEditViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.Categories = await _transactionService.GetCategoriesSelectListAsync();
            return View(model);
        }

        await _transactionService.UpdateTransactionAsync(model);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _transactionService.DeleteTransactionAsync(id);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> ExportCsv(int? categoryId, DateTime? fromDate, DateTime? toDate)
    {
        var csvBytes = await _transactionService.ExportTransactionsToCsvAsync(categoryId, fromDate, toDate);
        return File(csvBytes, "text/csv", $"Transactions_{DateTime.Today:yyyyMMdd}.csv");
    }
}