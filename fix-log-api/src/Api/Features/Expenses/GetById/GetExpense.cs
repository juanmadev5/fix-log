using FixLog.Api.Persistence;
using FixLog.Api.Shared.Errors;
using Microsoft.EntityFrameworkCore;

namespace FixLog.Api.Features.Expenses.GetById;

public sealed class GetExpense(AppDbContext db)
{
    public async Task<GetExpenseResponse> ExecuteAsync(int id, int userId, CancellationToken ct)
    {
        var expense = await db.Expenses.AsNoTracking()
            .FirstOrDefaultAsync(expense => expense.Id == id && expense.UserId == userId, ct)
            ?? throw new NotFoundAppException("EXPENSE_NOT_FOUND", $"Expense {id} was not found.");
        return GetExpenseResponse.From(expense);
    }
}
