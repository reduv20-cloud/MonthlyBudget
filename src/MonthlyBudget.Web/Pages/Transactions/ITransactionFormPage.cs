using Microsoft.AspNetCore.Mvc.Rendering;

namespace MonthlyBudget.Web.Pages.Transactions;

// Ce trebuie să aibă o pagină ca să poată folosi formularul comun (_TransactionForm).
// CreateModel și EditModel îl implementează amândouă.
public interface ITransactionFormPage
{
    TransactionInput Input { get; }
    SelectList Categories { get; }
}
