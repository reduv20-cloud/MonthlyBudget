using System.Globalization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MonthlyBudget.Web.Data;
using MonthlyBudget.Web.Models;

namespace MonthlyBudget.Web.Pages.History;

// Totalurile unei luni din an.
public record MonthRow(int Month, string Name, string ShortName, decimal Income, decimal Spent, decimal Saved)
{
    public decimal Balance => Income - Spent - Saved;
    public bool HasData => Income != 0 || Spent != 0 || Saved != 0;
}

public class IndexModel : PageModel
{
    private readonly BudgetDbContext _db;
    public IndexModel(BudgetDbContext db) => _db = db;

    public int Year { get; private set; }
    public List<MonthRow> Months { get; } = new();

    // Totalurile anului, calculate din cele 12 luni
    public decimal TotalIncome => Months.Sum(m => m.Income);
    public decimal TotalSpent => Months.Sum(m => m.Spent);
    public decimal TotalSaved => Months.Sum(m => m.Saved);
    public decimal TotalBalance => TotalIncome - TotalSpent - TotalSaved;

    // Ce procent din venit a fost pus deoparte (null dacă nu există venit: nu împărțim la zero)
    public decimal? SavingsRate => TotalIncome > 0 ? TotalSaved / TotalIncome * 100m : null;

    public async Task OnGetAsync(int? year)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        Year = year is >= 2000 and <= 2100 ? year.Value : today.Year;

        var start = new DateOnly(Year, 1, 1);
        var end = start.AddYears(1);

        // 1) Din baza de date: doar tranzacțiile anului (filtrare în SQL)
        var transactions = await _db.Transactions
            .Include(t => t.Category)
            .Where(t => t.Date >= start && t.Date < end)
            .ToListAsync();

        var savingsGroupIds = (await _db.Groups
                .Where(g => g.IsSavings)
                .Select(g => g.Id)
                .ToListAsync())
            .ToHashSet();

        // 2) În memorie: sumele pe fiecare lună (vezi limitarea SQLite cu decimal)
        var ro = CultureInfo.GetCultureInfo("ro-RO");

        for (int month = 1; month <= 12; month++)
        {
            var monthTransactions = transactions.Where(t => t.Date.Month == month).ToList();

            var income = monthTransactions
                .Where(t => t.Type == TransactionType.Income)
                .Sum(t => t.Amount);

            var expenses = monthTransactions
                .Where(t => t.Type == TransactionType.Expense && t.Category != null)
                .ToList();

            var saved = expenses.Where(t => savingsGroupIds.Contains(t.Category!.GroupId)).Sum(t => t.Amount);
            var spent = expenses.Where(t => !savingsGroupIds.Contains(t.Category!.GroupId)).Sum(t => t.Amount);

            Months.Add(new MonthRow(
                month,
                ro.DateTimeFormat.GetMonthName(month),
                ro.DateTimeFormat.GetAbbreviatedMonthName(month),
                income, spent, saved));
        }
    }
}
