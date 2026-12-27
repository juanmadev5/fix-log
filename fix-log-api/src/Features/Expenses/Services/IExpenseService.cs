using FixLog.Api.Features.Expenses.Dtos;
using FixLog.Api.Shared.Pagination;

namespace FixLog.Api.Features.Expenses.Services;

public interface IExpenseService
{
    Task<PagedResponse<ExpenseResponse>> ListAsync(int userId, PageRequest pageRequest, CancellationToken ct);

    Task<ExpenseResponse> GetAsync(int expenseId, int userId, CancellationToken ct);

    Task<ExpenseResponse> CreateAsync(CreateExpenseRequest request, int userId, CancellationToken ct);

    Task<ExpenseResponse> UpdateAsync(int expenseId, UpdateExpenseRequest request, int userId, CancellationToken ct);

    Task DeleteAsync(int expenseId, int userId, CancellationToken ct);
}
