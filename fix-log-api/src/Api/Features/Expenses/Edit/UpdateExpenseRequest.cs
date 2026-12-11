namespace FixLog.Api.Features.Expenses.Edit;

public sealed record UpdateExpenseRequest(string Title, string Details, float Price, int Quantity) : IExpenseInput;

public sealed class UpdateExpenseRequestValidator : ExpenseInputValidator<UpdateExpenseRequest>;
