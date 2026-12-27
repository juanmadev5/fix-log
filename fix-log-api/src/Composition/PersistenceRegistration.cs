using FixLog.Api.Configuration;
using FixLog.Api.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace FixLog.Api.Composition;

public static class PersistenceRegistration
{
    public static IServiceCollection AddPersistence(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<DatabaseMigrator>();
        services.AddDbContext<AppDbContext>((serviceProvider, options) => options.UseNpgsql(
            serviceProvider.GetRequiredService<IOptions<ConnectionStringsOptions>>().Value.DefaultConnection));

        return services;
    }

    public static void MigrateDatabase(this WebApplication app)
    {
        var databaseOptions = app.Services.GetRequiredService<IOptions<DatabaseOptions>>().Value;
        if (!databaseOptions.RunMigrations) return;

        app.Services.GetRequiredService<DatabaseMigrator>().Migrate();
    }
}
