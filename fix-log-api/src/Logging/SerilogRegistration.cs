using System.Security.Claims;
using Serilog;
using Serilog.Extensions.Hosting;

namespace FixLog.Api.Logging;

public static class SerilogRegistration
{
    private const string ApplicationName = "fix-log-api";
    private const string LogFilePath = "logs/fix-log-api-.log";
    private const string OutputTemplate =
        "[{Timestamp:HH:mm:ss} {Level:u3}] {CorrelationId} {SourceContext}: {Message:lj}{NewLine}{Exception}";

    public static void AddStructuredLogging(this WebApplicationBuilder builder)
    {
        builder.Host.UseSerilog((context, services, loggerConfiguration) => loggerConfiguration
            .ReadFrom.Configuration(context.Configuration)
            .ReadFrom.Services(services)
            .Enrich.FromLogContext()
            .Enrich.WithProperty("Application", ApplicationName)
            .WriteTo.Console(outputTemplate: OutputTemplate)
            .WriteTo.File(LogFilePath, outputTemplate: OutputTemplate, rollingInterval: RollingInterval.Day));

        // UseSerilog's DiagnosticContext binds properties through the static Log.Logger, which another
        // host in the same process resets on dispose, silently dropping them. Bind it to this host's logger.
        builder.Services.AddSingleton(services => new DiagnosticContext(services.GetRequiredService<Serilog.ILogger>()));
        builder.Services.AddSingleton<IDiagnosticContext>(services => services.GetRequiredService<DiagnosticContext>());
    }

    public static void UseStructuredRequestLogging(this WebApplication app)
    {
        app.UseSerilogRequestLogging(options =>
        {
            // The static Log.Logger belongs to whichever host was built last in the process.
            options.Logger = app.Services.GetRequiredService<Serilog.ILogger>();
            options.MessageTemplate = "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0} ms";
            options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
            {
                if (int.TryParse(httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
                {
                    diagnosticContext.Set("UserId", userId);
                }
            };
        });
    }
}
