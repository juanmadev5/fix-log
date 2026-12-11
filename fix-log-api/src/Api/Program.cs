using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using DbUp;
using FixLog.Api.Features.Auth;
using FixLog.Api.Features.Auth.Login;
using FixLog.Api.Features.Auth.Register;
using FixLog.Api.Features.Customers.Create;
using FixLog.Api.Features.Customers.Delete;
using FixLog.Api.Features.Customers.Edit;
using FixLog.Api.Features.Customers.GetAll;
using FixLog.Api.Features.Customers.GetById;
using FixLog.Api.Features.Expenses.Create;
using FixLog.Api.Features.Expenses.Delete;
using FixLog.Api.Features.Expenses.Edit;
using FixLog.Api.Features.Expenses.GetAll;
using FixLog.Api.Features.Expenses.GetById;
using FixLog.Api.Features.Reports.Create;
using FixLog.Api.Features.Reports.Delete;
using FixLog.Api.Features.Reports.Edit;
using FixLog.Api.Features.Reports.GetAll;
using FixLog.Api.Features.Reports.GetById;
using FixLog.Api.Middleware;
using FixLog.Api.Persistence;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Npgsql;
using Serilog;
using Serilog.Events;
using Serilog.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

const string applicationName = "fix-log-api";
// Readable one-line text; :lj renders string properties without quotes. The events stay
// structured (UserId, CustomerId, CorrelationId... are properties, not text), so a JSON or
// log-server sink added later gets every field without touching the log calls.
const string consoleOutputTemplate =
    "[{Timestamp:HH:mm:ss} {Level:u3}] {CorrelationId} {SourceContext}: {Message:lj}{NewLine}{Exception}";

// The overrides silence framework chatter that UseSerilogRequestLogging already summarizes
// in a single event per request; a "Serilog" configuration section can still override them.
builder.Host.UseSerilog((context, services, configuration) =>
    configuration
        .MinimumLevel.Information()
        .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
        .MinimumLevel.Override("Microsoft.EntityFrameworkCore", LogEventLevel.Warning)
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext()
        .Enrich.WithProperty("Application", applicationName)
        .WriteTo.Console(outputTemplate: consoleOutputTemplate));

// UseSerilog's DiagnosticContext binds properties through the static Log.Logger, which another
// host in the same process resets on dispose (Log.CloseAndFlush), silently dropping them.
// Bind it to this host's logger instead, so request enrichment such as UserId always lands.
builder.Services.AddSingleton(services => new DiagnosticContext(services.GetRequiredService<Serilog.ILogger>()));
builder.Services.AddSingleton<IDiagnosticContext>(services => services.GetRequiredService<DiagnosticContext>());

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower;
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

// MVC's JsonOptions above only governs controller request/response bodies - it has no effect on
// the generated OpenAPI schema. The schema is driven by this separate options object instead
// (also what a bare HttpResponse.WriteAsJsonAsync falls back to), so it needs the same policy
// or the OpenAPI docs describe a camelCase contract while the API actually speaks snake_case.
builder.Services.Configure<Microsoft.AspNetCore.Http.Json.JsonOptions>(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower;
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services.AddOpenApi("v1");

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddFixedWindowLimiter("auth", limiterOptions =>
    {
        limiterOptions.PermitLimit = 5;
        limiterOptions.Window = TimeSpan.FromMinutes(1);
        limiterOptions.QueueLimit = 0;
    });
});

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        var allowedOrigins = builder.Configuration
            .GetSection("CorsSettings:AllowedOrigins")
            .Get<string[]>() ?? [];

        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));


builder.Services.AddScoped<CreateCustomer>();
builder.Services.AddScoped<DeleteCustomer>();
builder.Services.AddScoped<UpdateCustomer>();
builder.Services.AddScoped<ListCustomers>();
builder.Services.AddScoped<GetCustomer>();
builder.Services.AddScoped<CreateExpense>();
builder.Services.AddScoped<DeleteExpense>();
builder.Services.AddScoped<UpdateExpense>();
builder.Services.AddScoped<ListExpenses>();
builder.Services.AddScoped<GetExpense>();
builder.Services.AddScoped<CreateReport>();
builder.Services.AddScoped<DeleteReport>();
builder.Services.AddScoped<UpdateReport>();
builder.Services.AddScoped<ListReports>();
builder.Services.AddScoped<GetReport>();
builder.Services.AddScoped<RegisterAccount>();
builder.Services.AddScoped<LoginAccount>();
builder.Services.AddScoped<JwtIssuer>();

builder.Services.AddValidatorsFromAssemblyContaining<RegisterRequestValidator>();

builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection(JwtSettings.SectionName));
builder.Services.Configure<BcryptSettings>(builder.Configuration.GetSection(BcryptSettings.SectionName));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
builder.Services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
    .Configure<IOptions<JwtSettings>>((bearerOptions, jwtSettingsOptions) =>
    {
        var jwtSettings = jwtSettingsOptions.Value;

        bearerOptions.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidAudience = jwtSettings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Secret))
        };
    });

var app = builder.Build();

if (app.Configuration.GetValue<bool>("RunMigrations"))
{
    const long advisoryLockKey = 851201;

    using var lockConnection = new NpgsqlConnection(connectionString);
    lockConnection.Open();

    using (var lockCommand = new NpgsqlCommand($"SELECT pg_advisory_lock({advisoryLockKey})", lockConnection))
    {
        lockCommand.ExecuteNonQuery();
    }

    var loggerFactory = app.Services.GetRequiredService<ILoggerFactory>();
    var migrationLogger = loggerFactory.CreateLogger("FixLog.Api.Migrations");

    try
    {
        migrationLogger.LogInformation("Applying pending database migrations");

        var upgrader = DeployChanges.To
            .PostgresqlDatabase(connectionString)
            .WithScriptsEmbeddedInAssembly(typeof(AppDbContext).Assembly)
            .WithTransactionPerScript()
            .LogTo(loggerFactory)
            .Build();

        var result = upgrader.PerformUpgrade();

        if (!result.Successful)
        {
            migrationLogger.LogError(result.Error, "Database migration failed");
            throw new InvalidOperationException("DbUp migration failed", result.Error);
        }

        migrationLogger.LogInformation("Database migrations applied successfully");
    }
    finally
    {
        using var unlockCommand = new NpgsqlCommand($"SELECT pg_advisory_unlock({advisoryLockKey})", lockConnection);
        unlockCommand.ExecuteNonQuery();
    }
}

app.UseMiddleware<CorrelationIdMiddleware>();
// After the correlation middleware so the request event carries its CorrelationId, and before
// the exception handler so it records the final status code of handled errors.
app.UseSerilogRequestLogging(options =>
{
    // Without an explicit logger the middleware writes through the static Log.Logger, which
    // belongs to whichever host was built last in the process (e.g. parallel test hosts).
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
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("../openapi/v1.json", "API v1"));
}

// Off where the API only listens on HTTP (Docker Compose, the http launch profile) or sits
// behind a TLS-terminating proxy: there is no HTTPS port to redirect to, and the middleware
// would only log a warning on every request.
if (app.Configuration.GetValue("UseHttpsRedirection", true))
{
    app.UseHttpsRedirection();
}

app.UseCors();

app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program;
