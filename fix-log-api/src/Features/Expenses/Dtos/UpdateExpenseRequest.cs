namespace FixLog.Api.Features.Expenses.Dtos;

public sealed record UpdateExpenseRequest(string Title, string Details, float Price, int Quantity)
    : ExpenseRequest(Title, Details, Price, Quantity);
