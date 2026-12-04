namespace ExpenseTracker.Models.Entities;

public class Transaction : BaseEntity
{
    public decimal Amount { get; set; }
    public string? Description { get; set; }
    public DateTime Date { get; set; }

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
}