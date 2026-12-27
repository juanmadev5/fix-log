using FixLog.Api.Features.Expenses.Domain;
using FixLog.Api.Features.Expenses.Dtos;
using FluentValidation;

namespace FixLog.Api.Features.Expenses.Validators;

public abstract class ExpenseRequestValidator<TRequest> : AbstractValidator<TRequest>
    where TRequest : ExpenseRequest
{
    protected ExpenseRequestValidator()
    {
        RuleFor(request => request.Title).NotEmpty().MaximumLength(Expense.MaxTitleLength);
        RuleFor(request => request.Details).NotEmpty();
        RuleFor(request => request.Price).InclusiveBetween(Expense.MinPrice, float.MaxValue);
        RuleFor(request => request.Quantity).InclusiveBetween(Expense.MinQuantity, int.MaxValue);
    }
}
