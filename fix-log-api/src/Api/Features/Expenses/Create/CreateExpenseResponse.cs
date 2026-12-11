namespace FixLog.Api.Features.Expenses.Create;

public sealed record CreateExpenseResponse(int Id, string Title, string Details, float Price, int Quantity)
{
    internal static CreateExpenseResponse From(Expense expense) =>
        new(expense.Id, expense.Title, expense.Details, expense.Price, expense.Quantity);
}
