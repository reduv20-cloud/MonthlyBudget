using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MonthlyBudget.Web.Data;
using MonthlyBudget.Web.Models;

namespace MonthlyBudget.Web.Pages.Transactions;

public class CreateModel : PageModel
{
    private readonly BudgetDbContext _db;
    public CreateModel(BudgetDbContext db) => _db = db;

    [BindProperty]
    public Transaction Input { get; set; } = new();

    public SelectList Categories { get; private set; } = default!;

    public async Task OnGetAsync()
    {
        Input.Date = DateOnly.FromDateTime(DateTime.Today);
        Input.Type = TransactionType.Expense;
        await LoadCategoriesAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (Input.Amount <= 0)
            ModelState.AddModelError("Input.Amount", "Suma trebuie să fie mai mare decât 0.");
        if (Input.Type == TransactionType.Expense && Input.CategoryId is null)
            ModelState.AddModelError("Input.CategoryId", "Alege o categorie pentru cheltuială.");

        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync();
            return Page();
        }

        _db.Transactions.Add(Input);
        await _db.SaveChangesAsync();
        return RedirectToPage("Index");
    }

    private async Task LoadCategoriesAsync()
    {
        var list = await _db.Categories.OrderBy(c => c.Name).ToListAsync();
        Categories = new SelectList(list, nameof(Category.Id), nameof(Category.Name));
    }
}
