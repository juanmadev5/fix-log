using FixLog.Api.Features.Expenses.Domain;
using FixLog.Api.Shared.Pagination;

namespace FixLog.Api.Features.Expenses.Repositories;

public interface IExpenseRepository
{
    Task<int> CountAsync(int userId, CancellationToken ct);

    Task<IReadOnlyList<Expense>> ListAsync(int userId, PageRequest pageRequest, CancellationToken ct);

    Task<Expense?> FindAsync(int expenseId, int userId, CancellationToken ct);

    Task AddAsync(Expense expense, CancellationToken ct);

    /// <summary>Saves the changes made to an expense returned by <see cref="FindAsync"/>.</summary>
    Task UpdateAsync(Expense expense, CancellationToken ct);

    /// <returns><c>false</c> when the user has no such expense.</returns>
    Task<bool> DeleteAsync(int expenseId, int userId, CancellationToken ct);
}
