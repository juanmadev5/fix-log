namespace FixLog.Api.Features.Expenses.Dtos;

public sealed record CreateExpenseRequest(string Title, string Details, float Price, int Quantity)
    : ExpenseRequest(Title, Details, Price, Quantity);
