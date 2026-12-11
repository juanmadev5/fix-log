using FixLog.Api.Persistence;
using FixLog.Api.Shared.Errors;
using FixLog.Api.Shared.Http;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace FixLog.Api.Features.Expenses.Edit;

public sealed class UpdateExpense(AppDbContext db, IValidator<UpdateExpenseRequest> validator)
{
    public async Task<UpdateExpenseResponse> ExecuteAsync(int id, UpdateExpenseRequest dto, int userId, CancellationToken ct)
    {
        (await validator.ValidateAsync(dto, ct)).ThrowIfInvalid();
        var expense = await db.Expenses
            .FirstOrDefaultAsync(expense => expense.Id == id && expense.UserId == userId, ct)
            ?? throw new NotFoundAppException("EXPENSE_NOT_FOUND", $"Expense {id} was not found.");
        expense.Title = dto.Title;
        expense.Details = dto.Details;
        expense.Price = dto.Price;
        expense.Quantity = dto.Quantity;
        await db.SaveChangesAsync(ct);
        return UpdateExpenseResponse.From(expense);
    }
}
