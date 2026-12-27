namespace FixLog.Api.Configuration;

public sealed class JwtOptions
{
    public const string SectionName = "JwtSettings";
    public const int MinSecretLength = 32;

    public string Secret { get; set; } = string.Empty;

    public string Issuer { get; set; } = string.Empty;

    public string Audience { get; set; } = string.Empty;

    public int ExpiryMinutes { get; set; } = 60;
}
