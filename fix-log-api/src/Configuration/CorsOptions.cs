namespace FixLog.Api.Configuration;

public sealed class CorsOptions
{
    public const string SectionName = "CorsSettings";

    public string[] AllowedOrigins { get; set; } = [];
}
