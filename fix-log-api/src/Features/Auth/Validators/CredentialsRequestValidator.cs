using FixLog.Api.Features.Auth.Dtos;
using FluentValidation;

namespace FixLog.Api.Features.Auth.Validators;

public abstract class CredentialsRequestValidator<TRequest> : AbstractValidator<TRequest>
    where TRequest : CredentialsRequest
{
    protected CredentialsRequestValidator()
    {
        RuleFor(request => request.Email).NotEmpty().EmailAddress();
        RuleFor(request => request.Password).NotEmpty();
    }
}
