using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MonthlyBudget.Web.Data;
using MonthlyBudget.Web.Models;

namespace MonthlyBudget.Web.Pages.Transactions;

public class CreateModel : PageModel, ITransactionFormPage
{
    private readonly BudgetDbContext _db;
    public CreateModel(BudgetDbContext db) => _db = db;

    [BindProperty]
    public TransactionInput Input { get; set; } = new();

    public SelectList Categories { get; private set; } = default!;

    public async Task OnGetAsync()
    {
        await LoadCategoriesAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        // Regulile de validare sunt acum în TransactionInput.Validate()
        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync();
            return Page();
        }

        var entity = new Transaction();
        Input.ApplyTo(entity);

        _db.Transactions.Add(entity);
        await _db.SaveChangesAsync();

        return RedirectToPage("Index", new { year = entity.Date.Year, month = entity.Date.Month });
    }

    private async Task LoadCategoriesAsync()
    {
        var list = await _db.Categories.OrderBy(c => c.Name).ToListAsync();
        Categories = new SelectList(list, nameof(Category.Id), nameof(Category.Name));
    }
}
