using System.ComponentModel.DataAnnotations;
using MonthlyBudget.Web.Models;

namespace MonthlyBudget.Web.Pages.Transactions;

// Clasa folosită DOAR de formulare (Create și Edit).
// Conține numai câmpurile pe care utilizatorul are voie să le trimită:
// fără Id și fără proprietăți de navigare => nu e posibil overposting.
public class TransactionInput : IValidatableObject
{
    [Display(Name = "Tip")]
    public TransactionType Type { get; set; } = TransactionType.Expense;

    [Display(Name = "Data")]
    public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [Display(Name = "Sumă")]
    public decimal Amount { get; set; }

    [Display(Name = "Categorie")]
    public int? CategoryId { get; set; }

    [Display(Name = "Notă")]
    [StringLength(200, ErrorMessage = "Nota poate avea maximum 200 de caractere.")]
    public string? Note { get; set; }

    // Reguli de validare care implică logica aplicației.
    // ASP.NET Core le rulează automat la model binding.
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Amount <= 0)
            yield return new ValidationResult(
                "Suma trebuie să fie mai mare decât 0.", new[] { nameof(Amount) });

        if (Type == TransactionType.Expense && CategoryId is null)
            yield return new ValidationResult(
                "Alege o categorie pentru cheltuială.", new[] { nameof(CategoryId) });
    }

    // Entitate -> formular (la deschiderea paginii Edit)
    public static TransactionInput FromEntity(Transaction t) => new()
    {
        Type = t.Type,
        Date = t.Date,
        Amount = t.Amount,
        CategoryId = t.CategoryId,
        Note = t.Note
    };

    // Formular -> entitate (la salvare, în Create și Edit)
    public void ApplyTo(Transaction t)
    {
        t.Type = Type;
        t.Date = Date;
        t.Amount = Amount;
        t.CategoryId = CategoryId;
        t.Note = Note;
    }
}
