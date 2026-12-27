namespace FixLog.Api.Features.Auth.Domain;

public sealed class InvalidCredentialsException() : Exception("The email or password is incorrect.");
