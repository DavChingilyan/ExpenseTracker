namespace ExpenseTracker.Models.Entities;

public class Budget : BaseEntity
{
    public decimal MonthlyLimit { get; set; }
    public int Month { get; set; }
    public int Year { get; set; }

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
}