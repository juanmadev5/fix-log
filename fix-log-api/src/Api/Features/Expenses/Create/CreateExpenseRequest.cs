namespace FixLog.Api.Features.Expenses.Create;

public sealed record CreateExpenseRequest(string Title, string Details, float Price, int Quantity) : IExpenseInput;

public sealed class CreateExpenseRequestValidator : ExpenseInputValidator<CreateExpenseRequest>;
