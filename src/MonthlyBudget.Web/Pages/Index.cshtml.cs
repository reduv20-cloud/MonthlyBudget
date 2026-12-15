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

// O felie din graficul donut: cât s-a cheltuit pe o categorie.
public record CategorySlice(int Id, string Name, decimal Amount, string Color);

// O bară din graficul pe zile.
public record DayPoint(int Day, decimal Amount);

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
    public List<CategorySlice> CategorySlices { get; } = new();
    public List<DayPoint> DailySpending { get; } = new();

    // Paleta categorică (ordine fixă, validată pentru daltonism pe perechi adiacente).
    // Fiecare categorie primește mereu aceeași culoare: culoarea urmează categoria, nu clasamentul.
    private static readonly string[] Palette =
        { "#257de0", "#f47230", "#00b894", "#f2a600", "#ee7fac", "#008a17", "#6a4ce2", "#ec4647" };
    private const string OtherColor = "#8e8e93";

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

        // ----- Date pentru grafice -----
        // Doar cheltuielile reale (fără economii: banii puși deoparte nu sunt "cheltuiți").
        var savingsGroupIds = groups.Where(g => g.IsSavings).Select(g => g.Id).ToHashSet();
        var spending = expenses.Where(t => !savingsGroupIds.Contains(t.Category!.GroupId)).ToList();

        // Culoarea fiecărei categorii se stabilește după ordinea Id-urilor, deci e stabilă de la o lună la alta.
        var allCategories = await _db.Categories.OrderBy(c => c.Id).ToListAsync();
        var spendingCategories = allCategories.Where(c => !savingsGroupIds.Contains(c.GroupId)).ToList();

        decimal other = 0m;
        for (int i = 0; i < spendingCategories.Count; i++)
        {
            var c = spendingCategories[i];
            var amount = spending.Where(t => t.CategoryId == c.Id).Sum(t => t.Amount);
            if (amount <= 0) continue;

            if (i < Palette.Length - 1)
                CategorySlices.Add(new CategorySlice(c.Id, c.Name, amount, Palette[i]));
            else
                other += amount; // peste 7 categorii, restul intră la "Altele" (nu inventăm culori noi)
        }
        if (other > 0)
            CategorySlices.Add(new CategorySlice(0, "Altele", other, OtherColor));

        // Cheltuieli pe fiecare zi a lunii (inclusiv zilele fără cheltuieli, cu 0)
        int daysInMonth = DateTime.DaysInMonth(Year, Month);
        for (int day = 1; day <= daysInMonth; day++)
        {
            var amount = spending.Where(t => t.Date.Day == day).Sum(t => t.Amount);
            DailySpending.Add(new DayPoint(day, amount));
        }

        Saved = Groups.Where(r => r.IsSavings).Sum(r => r.Actual);
        Spent = Groups.Where(r => !r.IsSavings).Sum(r => r.Actual);
        Balance = Income - Spent - Saved;
    }
}
