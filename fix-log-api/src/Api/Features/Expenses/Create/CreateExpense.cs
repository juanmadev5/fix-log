using FixLog.Api.Persistence;
using FixLog.Api.Shared.Http;
using FluentValidation;

namespace FixLog.Api.Features.Expenses.Create;

public sealed class CreateExpense(AppDbContext db, IValidator<CreateExpenseRequest> validator, ILogger<CreateExpense> logger)
{
    public async Task<CreateExpenseResponse> ExecuteAsync(CreateExpenseRequest dto, int userId, CancellationToken ct)
    {
        (await validator.ValidateAsync(dto, ct)).ThrowIfInvalid();
        var expense = new Expense
        {
            UserId = userId,
            Title = dto.Title,
            Details = dto.Details,
            Price = dto.Price,
            Quantity = dto.Quantity
        };
        db.Expenses.Add(expense);
        await db.SaveChangesAsync(ct);
        logger.LogInformation("Expense {ExpenseId} created for user {UserId}", expense.Id, userId);
        return CreateExpenseResponse.From(expense);
    }
}
