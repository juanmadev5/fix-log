namespace FixLog.Api.Features.Expenses.GetById;

public sealed record GetExpenseResponse(int Id, string Title, string Details, float Price, int Quantity)
{
    internal static GetExpenseResponse From(Expense expense) =>
        new(expense.Id, expense.Title, expense.Details, expense.Price, expense.Quantity);
}
