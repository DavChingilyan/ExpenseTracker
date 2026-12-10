using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Models.ViewModels;

public class InitialBalanceViewModel
{
    [Required(ErrorMessage = "Please enter your current balance")]
    [Range(0, 1000000000, ErrorMessage = "Balance cannot be negative")]
    [Display(Name = "Current Available Money")]
    public decimal InitialBalance { get; set; }

    [Required]
    [MaxLength(10)]
    public string Currency { get; set; } = "AMD";
}