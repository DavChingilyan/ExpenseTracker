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

    
    public async Task<IActionResult> Index(int? categoryId)
    {
        var transactions = await _transactionService.GetAllTransactionsAsync(categoryId);
        ViewBag.Categories = await _transactionService.GetCategoriesSelectListAsync();
        ViewBag.SelectedCategoryId = categoryId;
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

    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _transactionService.DeleteTransactionAsync(id);
        return RedirectToAction(nameof(Index));
    }
}