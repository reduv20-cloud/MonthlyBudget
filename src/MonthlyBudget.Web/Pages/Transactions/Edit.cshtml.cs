using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MonthlyBudget.Web.Data;
using MonthlyBudget.Web.Models;

namespace MonthlyBudget.Web.Pages.Transactions;

public class EditModel : PageModel, ITransactionFormPage
{
    private readonly BudgetDbContext _db;
    public EditModel(BudgetDbContext db) => _db = db;

    [BindProperty]
    public TransactionInput Input { get; set; } = new();

    public SelectList Categories { get; private set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var entity = await _db.Transactions.FindAsync(id);
        if (entity is null)
            return NotFound();

        Input = TransactionInput.FromEntity(entity);
        await LoadCategoriesAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        // Id-ul vine din adresă (/Transactions/Edit/5), NU din formular.
        var entity = await _db.Transactions.FindAsync(id);
        if (entity is null)
            return NotFound();

        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync();
            return Page();
        }

        // EF Core urmărește entitatea încărcată mai sus (change tracking):
        // modificăm proprietățile, iar SaveChanges generează UPDATE doar pentru ce s-a schimbat.
        Input.ApplyTo(entity);
        await _db.SaveChangesAsync();

        return RedirectToPage("Index", new { year = entity.Date.Year, month = entity.Date.Month });
    }

    private async Task LoadCategoriesAsync()
    {
        var list = await _db.Categories.OrderBy(c => c.Name).ToListAsync();
        Categories = new SelectList(list, nameof(Category.Id), nameof(Category.Name));
    }
}
