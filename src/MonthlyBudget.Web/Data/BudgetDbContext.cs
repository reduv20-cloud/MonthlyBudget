using Microsoft.EntityFrameworkCore;
using MonthlyBudget.Web.Models;

namespace MonthlyBudget.Web.Data;

public class BudgetDbContext : DbContext
{
    public BudgetDbContext(DbContextOptions<BudgetDbContext> options) : base(options) { }

    public DbSet<BudgetGroup> Groups => Set<BudgetGroup>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Transaction> Transactions => Set<Transaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BudgetGroup>().HasData(
            new BudgetGroup { Id = 1, Name = "Necesitati", TargetPercent = 50},
            new BudgetGroup { Id = 2, Name = "Dorinte", TargetPercent = 30},
            new BudgetGroup { Id = 3, Name = "Economii", TargetPercent = 20, IsSavings = true}
            );

        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Economii", GroupId = 3, TargetPercent = 10 },
            new Category { Id = 2, Name = "Fond de urgenta", GroupId = 3, TargetPercent = 5 },
            new Category { Id = 3, Name = "Vacanta", GroupId = 3, TargetPercent = 5 },
            new Category { Id = 4, Name = "Chirie", GroupId = 1 },
            new Category { Id = 5, Name = "Utilitati", GroupId = 1 },
            new Category { Id = 6, Name = "Mancare", GroupId = 1},
            new Category { Id = 7, Name = "Restaurante", GroupId = 2},
            new Category { Id = 8, Name = "Distractie", GroupId = 2}
            ); 
    }
}