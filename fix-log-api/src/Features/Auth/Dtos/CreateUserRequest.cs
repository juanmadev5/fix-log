namespace FixLog.Api.Features.Auth.Dtos;

public sealed record CreateUserRequest(string Email, string Password) : CredentialsRequest(Email, Password);
