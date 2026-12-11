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

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, configuration) =>
    configuration
        .ReadFrom.Configuration(context.Configuration)
        .Enrich.FromLogContext()
        .WriteTo.Console());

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

    try
    {
        Log.Information("Applying pending database migrations");

        var upgrader = DeployChanges.To
            .PostgresqlDatabase(connectionString)
            .WithScriptsEmbeddedInAssembly(typeof(AppDbContext).Assembly)
            .WithTransactionPerScript()
            .LogToConsole()
            .Build();

        var result = upgrader.PerformUpgrade();

        if (!result.Successful)
        {
            Log.Error(result.Error, "Database migration failed");
            throw new InvalidOperationException("DbUp migration failed", result.Error);
        }

        Log.Information("Database migrations applied successfully");
    }
    finally
    {
        using var unlockCommand = new NpgsqlCommand($"SELECT pg_advisory_unlock({advisoryLockKey})", lockConnection);
        unlockCommand.ExecuteNonQuery();
    }
}

app.UseMiddleware<CorrelationIdMiddleware>();
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("../openapi/v1.json", "API v1"));
}

app.UseHttpsRedirection();

app.UseCors();

app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program;
