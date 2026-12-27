namespace FixLog.Api.Features.Expenses.Dtos;

public abstract record ExpenseRequest(string Title, string Details, float Price, int Quantity);
