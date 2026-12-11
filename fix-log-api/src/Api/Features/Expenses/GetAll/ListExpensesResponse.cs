namespace FixLog.Api.Features.Expenses.GetAll;

public sealed record ListExpensesResponse(int Id, string Title, string Details, float Price, int Quantity)
{
    internal static ListExpensesResponse From(Expense expense) =>
        new(expense.Id, expense.Title, expense.Details, expense.Price, expense.Quantity);
}
