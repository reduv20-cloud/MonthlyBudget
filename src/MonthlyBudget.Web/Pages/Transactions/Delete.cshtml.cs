using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MonthlyBudget.Web.Data;
using MonthlyBudget.Web.Models;

namespace MonthlyBudget.Web.Pages.Transactions;

public class DeleteModel : PageModel
{
    private readonly BudgetDbContext _db;
    public DeleteModel(BudgetDbContext db) => _db = db;

    public Transaction Item { get; private set; } = default!;

    // GET: doar afișează ce urmează să ștergi
    public async Task<IActionResult> OnGetAsync(int id)
    {
        var item = await _db.Transactions
            .Include(t => t.Category)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (item is null)
            return NotFound();

        Item = item;
        return Page();
    }

    // POST: șterge efectiv, după confirmare
    public async Task<IActionResult> OnPostAsync(int id)
    {
        var item = await _db.Transactions.FindAsync(id);
        if (item is null)
            return NotFound();

        _db.Transactions.Remove(item);
        await _db.SaveChangesAsync();

        return RedirectToPage("Index", new { year = item.Date.Year, month = item.Date.Month });
    }
}
