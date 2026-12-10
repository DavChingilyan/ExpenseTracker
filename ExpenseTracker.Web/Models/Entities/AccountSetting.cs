namespace ExpenseTracker.Models.Entities;

public class AccountSetting : BaseEntity
{
    public decimal InitialBalance { get; set; }
    public string Currency { get; set; } = "AMD";
    public bool IsConfigured { get; set; }
}
