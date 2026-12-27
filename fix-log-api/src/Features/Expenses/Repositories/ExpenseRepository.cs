using FixLog.Api.Features.Expenses.Domain;
using FixLog.Api.Persistence;
using FixLog.Api.Shared.Pagination;
using Microsoft.EntityFrameworkCore;

namespace FixLog.Api.Features.Expenses.Repositories;

public sealed class ExpenseRepository(AppDbContext dbContext) : IExpenseRepository
{
    public Task<int> CountAsync(int userId, CancellationToken ct) =>
        dbContext.Expenses.CountAsync(expense => expense.UserId == userId, ct);

    public Task<IReadOnlyList<Expense>> ListAsync(int userId, PageRequest pageRequest, CancellationToken ct) =>
        dbContext.Expenses.AsNoTracking().Where(expense => expense.UserId == userId)
            .OrderBy(expense => expense.Id)
            .ToPageAsync(pageRequest, ct);

    public Task<Expense?> FindAsync(int expenseId, int userId, CancellationToken ct) =>
        dbContext.Expenses.FirstOrDefaultAsync(expense => expense.Id == expenseId && expense.UserId == userId, ct);

    public Task AddAsync(Expense expense, CancellationToken ct)
    {
        dbContext.Expenses.Add(expense);
        return dbContext.SaveChangesAsync(ct);
    }

    public Task UpdateAsync(Expense expense, CancellationToken ct) => dbContext.SaveChangesAsync(ct);

    public async Task<bool> DeleteAsync(int expenseId, int userId, CancellationToken ct)
    {
        var deletedCount = await dbContext.Expenses
            .Where(expense => expense.Id == expenseId && expense.UserId == userId)
            .ExecuteDeleteAsync(ct);

        return deletedCount > 0;
    }
}
