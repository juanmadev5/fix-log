namespace FixLog.Api.Features.Auth.Dtos;

public abstract record CredentialsRequest(string Email, string Password);
