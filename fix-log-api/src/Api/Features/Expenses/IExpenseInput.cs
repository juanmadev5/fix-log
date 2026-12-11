using FluentValidation;

namespace FixLog.Api.Features.Expenses;

public interface IExpenseInput
{
    string Title { get; }
    string Details { get; }
    float Price { get; }
    int Quantity { get; }
}

public abstract class ExpenseInputValidator<T> : AbstractValidator<T> where T : IExpenseInput
{
    protected ExpenseInputValidator()
    {
        RuleFor(dto => dto.Title).NotEmpty().MaximumLength(100);
        RuleFor(dto => dto.Details).NotEmpty();
        RuleFor(dto => dto.Price).InclusiveBetween(0.01f, float.MaxValue);
        RuleFor(dto => dto.Quantity).InclusiveBetween(1, int.MaxValue);
    }
}
