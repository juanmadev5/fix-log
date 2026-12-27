using FixLog.Api.Features.Expenses.Domain;
using FixLog.Api.Features.Expenses.Dtos;
using FixLog.Api.Features.Expenses.Repositories;
using FixLog.Api.Shared.Pagination;

namespace FixLog.Api.Features.Expenses.Services;

public sealed class ExpenseService(IExpenseRepository expenseRepository) : IExpenseService
{
    public async Task<PagedResponse<ExpenseResponse>> ListAsync(int userId, PageRequest pageRequest, CancellationToken ct)
    {
        var totalCount = await expenseRepository.CountAsync(userId, ct);
        var expenses = await expenseRepository.ListAsync(userId, pageRequest, ct);

        return new(expenses.Select(ExpenseResponse.From).ToList(), pageRequest.Page, pageRequest.PageSize, totalCount);
    }

    public async Task<ExpenseResponse> GetAsync(int expenseId, int userId, CancellationToken ct) =>
        ExpenseResponse.From(await FindOwnedAsync(expenseId, userId, ct));

    public async Task<ExpenseResponse> CreateAsync(CreateExpenseRequest request, int userId, CancellationToken ct)
    {
        var expense = new Expense
        {
            UserId = userId,
            Title = request.Title,
            Details = request.Details,
            Price = request.Price,
            Quantity = request.Quantity
        };
        await expenseRepository.AddAsync(expense, ct);

        return ExpenseResponse.From(expense);
    }

    public async Task<ExpenseResponse> UpdateAsync(int expenseId, UpdateExpenseRequest request, int userId, CancellationToken ct)
    {
        var expense = await FindOwnedAsync(expenseId, userId, ct);
        expense.Title = request.Title;
        expense.Details = request.Details;
        expense.Price = request.Price;
        expense.Quantity = request.Quantity;
        await expenseRepository.UpdateAsync(expense, ct);

        return ExpenseResponse.From(expense);
    }

    public async Task DeleteAsync(int expenseId, int userId, CancellationToken ct)
    {
        var isDeleted = await expenseRepository.DeleteAsync(expenseId, userId, ct);
        if (!isDeleted) throw new ExpenseNotFoundException(expenseId);
    }

    private async Task<Expense> FindOwnedAsync(int expenseId, int userId, CancellationToken ct) =>
        await expenseRepository.FindAsync(expenseId, userId, ct) ?? throw new ExpenseNotFoundException(expenseId);
}
