namespace FixLog.Api.Shared.Errors;

public sealed class InvalidCredentialsException()
    : AppException("INVALID_CREDENTIALS", "The email or password is incorrect.")
{
}
