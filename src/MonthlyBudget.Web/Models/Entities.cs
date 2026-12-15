using System.ComponentModel.DataAnnotations;

namespace MonthlyBudget.Web.Models;


public class BudgetGroup
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal TargetPercent { get; set; }
    public bool IsSavings { get; set; }
    public List<Category> Categories { get; set; } = new();
}

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int GroupId { get; set; }
    public BudgetGroup? Group { get; set; }
    public decimal? MonthlyLimit { get; set; }
    public decimal? TargetPercent { get; set; }
    public List<Transaction> Transactions { get; set; } = new();
}

public enum TransactionType
{
    [Display(Name = "Venit")] Income,
    [Display(Name = "Cheltuială")] Expense
}

public class Transaction
{
    public int Id { get; set; }
    public DateOnly Date { get; set; }
    public decimal Amount { get; set; }
    public TransactionType Type { get; set; }
    public int? CategoryId { get; set; }
    public Category? Category { get; set; }
    public string? Note { get; set; }
}