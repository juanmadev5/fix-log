using FixLog.Api.Features.Customers.Domain;
using FixLog.Api.Features.Customers.Dtos;
using FluentValidation;

namespace FixLog.Api.Features.Customers.Validators;

public abstract class CustomerRequestValidator<TRequest> : AbstractValidator<TRequest>
    where TRequest : CustomerRequest
{
    protected CustomerRequestValidator()
    {
        RuleFor(request => request.Name).NotEmpty().MaximumLength(Customer.MaxNameLength);
        RuleFor(request => request.Email).NotEmpty().EmailAddress();
        RuleFor(request => request.PhoneNumber).NotEmpty().MaximumLength(Customer.MaxPhoneNumberLength);
    }
}
