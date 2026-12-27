using FixLog.Api.Configuration;
using Microsoft.Extensions.Options;

namespace FixLog.Api.Composition;

public static class CorsRegistration
{
    public static IServiceCollection AddAppCors(this IServiceCollection services)
    {
        services.AddCors();
        services.AddOptions<Microsoft.AspNetCore.Cors.Infrastructure.CorsOptions>()
            .Configure<IOptions<CorsOptions>>((frameworkOptions, corsOptions) =>
                frameworkOptions.AddDefaultPolicy(policy => policy
                    .WithOrigins(corsOptions.Value.AllowedOrigins)
                    .AllowAnyHeader()
                    .AllowAnyMethod()));

        return services;
    }
}
