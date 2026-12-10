using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ExpenseTracker.Models.ViewModels;

public class BudgetCreateViewModel
{
    [Required(ErrorMessage = "Please select an expense category")]
    [Display(Name = "Expense Category")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Monthly limit is required")]
    [Range(1, 100000000, ErrorMessage = "Limit must be greater than 0")]
    [Display(Name = "Monthly Limit")]
    public decimal MonthlyLimit { get; set; }

    [Range(1, 12)]
    public int Month { get; set; } = DateTime.Today.Month;

    [Range(2020, 2100)]
    public int Year { get; set; } = DateTime.Today.Year;

    public IEnumerable<SelectListItem>? ExpenseCategories { get; set; }
}