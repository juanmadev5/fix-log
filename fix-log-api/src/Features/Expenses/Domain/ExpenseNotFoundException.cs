namespace FixLog.Api.Features.Expenses.Domain;

public sealed class ExpenseNotFoundException(int expenseId) : Exception($"Expense {expenseId} was not found.");
