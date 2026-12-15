using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MonthlyBudget.Web.Data;
using MonthlyBudget.Web.Models;
using MonthlyBudget.Web.Services;

namespace MonthlyBudget.Web.Pages;

// Un rând din tabelul de grupe de pe dashboard.
public record GroupRow(
    int Id,
    string Name,
    bool IsSavings,
    decimal TargetPercent,
    decimal Target,
    decimal Actual,
    BudgetStatus Status)
{
    // Lățimea barei de progres (0–100). Plafonăm la 100 ca bara să nu iasă din chenar.
    public int ProgressPercent =>
        Target <= 0
            ? (Actual > 0 ? 100 : 0)
            : (int)Math.Min(100m, Math.Round(Actual / Target * 100m));
}

public class IndexModel : PageModel
{
    private readonly BudgetDbContext _db;
    public IndexModel(BudgetDbContext db) => _db = db;

    public int Year { get; private set; }
    public int Month { get; private set; }
    public DateOnly CurrentMonth => new(Year, Month, 1);

    public decimal Income { get; private set; }
    public decimal Spent { get; private set; }
    public decimal Saved { get; private set; }
    public decimal Balance { get; private set; }

    public List<GroupRow> Groups { get; } = new();

    public async Task OnGetAsync(int? year, int? month)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        Year = year ?? today.Year;
        Month = month is >= 1 and <= 12 ? month.Value : today.Month;

        var start = CurrentMonth;
        var end = start.AddMonths(1);

        // 1) Aducem din baza de date doar tranzacțiile lunii (filtrare în SQL)...
        var transactions = await _db.Transactions
            .Include(t => t.Category)
            .Where(t => t.Date >= start && t.Date < end)
            .ToListAsync();

        var groups = await _db.Groups.OrderBy(g => g.Id).ToListAsync();

        // 2) ...și facem sumele în memorie (LINQ to Objects).
        // De ce: SQLite nu are tip decimal nativ, iar agregările pe decimal
        // nu sunt garantate în SQL. Pentru o lună de date, calculul în memorie e instant.
        Income = transactions
            .Where(t => t.Type == TransactionType.Income)
            .Sum(t => t.Amount);

        var expenses = transactions
            .Where(t => t.Type == TransactionType.Expense && t.Category != null)
            .ToList();

        foreach (var g in groups)
        {
            var actual = expenses
                .Where(t => t.Category!.GroupId == g.Id)
                .Sum(t => t.Amount);

            var target = BudgetCalculator.Target(Income, g.TargetPercent);

            var status = g.IsSavings
                ? BudgetCalculator.SavingsStatus(actual, target)
                : BudgetCalculator.SpendingStatus(actual, target);

            Groups.Add(new GroupRow(g.Id, g.Name, g.IsSavings, g.TargetPercent, target, actual, status));
        }

        Saved = Groups.Where(r => r.IsSavings).Sum(r => r.Actual);
        Spent = Groups.Where(r => !r.IsSavings).Sum(r => r.Actual);
        Balance = Income - Spent - Saved;
    }
}
