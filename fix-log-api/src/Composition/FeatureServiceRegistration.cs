using FixLog.Api.Logging;

namespace FixLog.Api.Composition;

public static class FeatureServiceRegistration
{
    /// <summary>Registers a feature service behind the decorator that logs each of its operations.</summary>
    public static IServiceCollection AddFeatureService<TService, TImplementation>(this IServiceCollection services)
        where TService : class
        where TImplementation : class, TService
    {
        services.AddScoped<TImplementation>();
        services.AddScoped(serviceProvider => OperationLoggingProxy<TService>.Wrap(
            serviceProvider.GetRequiredService<TImplementation>(),
            serviceProvider.GetRequiredService<ILogger<TImplementation>>()));

        return services;
    }
}
