
using ExpenseTracker.Web.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Models.ViewModels;

public class CategoryCreateViewModel
{
    [Required(ErrorMessage = "Category name is required")]
    [MaxLength(50, ErrorMessage = "Name cannot exceed 50 characters")]
    [Display(Name = "Category Name")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please select transaction type")]
    [Display(Name = "Type")]
    public TransactionType Type { get; set; }
}