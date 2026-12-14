using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MonthlyBudget.Web.Data;
using MonthlyBudget.Web.Models;

namespace MonthlyBudget.Web.Pages.Transactions;

public class IndexModel : PageModel
{
    private readonly BudgetDbContext _db;
    public IndexModel(BudgetDbContext db) => _db = db;

    public List<Transaction> Items { get; private set; } = new();
    public int Year { get; private set; }
    public int Month { get; private set; }

    public async Task OnGetAsync(int? year, int? month)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        Year = year ?? today.Year;
        Month = month is >= 1 and <= 12 ? month.Value : today.Month;

        var start = new DateOnly(Year, Month, 1);
        var end = start.AddMonths(1);

        Items = await _db.Transactions
            .Include(t => t.Category)
            .Where(t => t.Date >= start && t.Date < end)
            .OrderByDescending(t => t.Date)
            .ToListAsync();
    }
}
