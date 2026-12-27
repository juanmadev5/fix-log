using FixLog.Api.Features.Auth.Domain;
using FixLog.Api.Features.Auth.Dtos;
using FluentValidation;

namespace FixLog.Api.Features.Auth.Validators;

public sealed class CreateUserRequestValidator : CredentialsRequestValidator<CreateUserRequest>
{
    public CreateUserRequestValidator()
    {
        RuleFor(request => request.Password).MinimumLength(User.MinPasswordLength);
    }
}
