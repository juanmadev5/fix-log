using FixLog.Api.Persistence;
using FixLog.Api.Shared.Errors;
using Microsoft.EntityFrameworkCore;

namespace FixLog.Api.Features.Expenses.Delete;

public sealed class DeleteExpense(AppDbContext db, ILogger<DeleteExpense> logger)
{
    public async Task ExecuteAsync(int id, int userId, CancellationToken ct)
    {
        var deleted = await db.Expenses.Where(expense => expense.Id == id && expense.UserId == userId).ExecuteDeleteAsync(ct);
        if (deleted == 0)
            throw new NotFoundAppException("EXPENSE_NOT_FOUND", $"Expense {id} was not found.");
        logger.LogInformation("Expense {ExpenseId} deleted for user {UserId}", id, userId);
    }
}
