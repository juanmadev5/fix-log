namespace FixLog.Api.Features.Auth.Dtos;

public sealed record CreateAccessTokenRequest(string Email, string Password) : CredentialsRequest(Email, Password);
