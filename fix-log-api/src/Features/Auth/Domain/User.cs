namespace FixLog.Api.Features.Auth.Domain;

public sealed class User
{
    public const int MinPasswordLength = 6;

    public int Id { get; set; }

    public required string Email { get; set; }

    public required string PasswordHash { get; set; }
}
