using FluentValidation;

namespace FixLog.Api.Features.Customers;

public interface ICustomerInput
{
    string Name { get; }
    string Email { get; }
    string PhoneNumber { get; }
}

public abstract class CustomerInputValidator<T> : AbstractValidator<T> where T : ICustomerInput
{
    protected CustomerInputValidator()
    {
        RuleFor(dto => dto.Name).NotEmpty().MaximumLength(100);
        RuleFor(dto => dto.Email).NotEmpty().EmailAddress();
        RuleFor(dto => dto.PhoneNumber).NotEmpty().MaximumLength(20);
    }
}
