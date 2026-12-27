using FixLog.Api.Features.Expenses.Domain;
using FixLog.Api.Shared.Logging;

namespace FixLog.Api.Features.Expenses.Dtos;

public sealed record ExpenseResponse(int Id, string Title, string Details, float Price, int Quantity) : ILoggable
{
    public static ExpenseResponse From(Expense expense) =>
        new(expense.Id, expense.Title, expense.Details, expense.Price, expense.Quantity);

    public IReadOnlyDictionary<string, object?> ToLogFields() =>
        new Dictionary<string, object?> { [nameof(Id)] = Id };
}
