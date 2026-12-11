namespace FixLog.Api.Features.Expenses.Edit;

public sealed record UpdateExpenseResponse(int Id, string Title, string Details, float Price, int Quantity)
{
    internal static UpdateExpenseResponse From(Expense expense) =>
        new(expense.Id, expense.Title, expense.Details, expense.Price, expense.Quantity);
}
