namespace FixLog.Api.Configuration;

public static class OptionsBinding
{
    public static IServiceCollection AddAppOptions(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<BcryptOptions>(configuration.GetSection(BcryptOptions.SectionName));
        services.Configure<CorsOptions>(configuration.GetSection(CorsOptions.SectionName));
        services.Configure<DatabaseOptions>(configuration.GetSection(DatabaseOptions.SectionName));
        services.Configure<HttpsRedirectionOptions>(configuration.GetSection(HttpsRedirectionOptions.SectionName));

        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .Validate(
                jwtOptions => jwtOptions.Secret.Length >= JwtOptions.MinSecretLength,
                $"{JwtOptions.SectionName}:{nameof(JwtOptions.Secret)} needs at least {JwtOptions.MinSecretLength} characters.")
            .ValidateOnStart();

        services.AddOptions<ConnectionStringsOptions>()
            .Bind(configuration.GetSection(ConnectionStringsOptions.SectionName))
            .Validate(
                connectionStrings => !string.IsNullOrWhiteSpace(connectionStrings.DefaultConnection),
                $"{ConnectionStringsOptions.SectionName}:{nameof(ConnectionStringsOptions.DefaultConnection)} is required.")
            .ValidateOnStart();

        return services;
    }
}
