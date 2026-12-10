using ExpenseTracker.Models.Entities;
using ExpenseTracker.Web.Models.Enums;

using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<Budget> Budgets => Set<Budget>();
    public DbSet<AccountSetting> AccountSettings => Set<AccountSetting>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Transaction>()
            .Property(t => t.Amount)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<Budget>()
            .Property(b => b.MonthlyLimit)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<AccountSetting>()
            .Property(a => a.InitialBalance)
            .HasColumnType("decimal(18,2)");

        var seedDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Salary", Type = TransactionType.Income, CreatedAt = seedDate },
            new Category { Id = 2, Name = "Freelance", Type = TransactionType.Income, CreatedAt = seedDate },
            new Category { Id = 3, Name = "Food & Groceries", Type = TransactionType.Expense, CreatedAt = seedDate },
            new Category { Id = 4, Name = "Transport", Type = TransactionType.Expense, CreatedAt = seedDate },
            new Category { Id = 5, Name = "Utilities", Type = TransactionType.Expense, CreatedAt = seedDate },
            new Category { Id = 6, Name = "Entertainment", Type = TransactionType.Expense, CreatedAt = seedDate }
        );
    }
}