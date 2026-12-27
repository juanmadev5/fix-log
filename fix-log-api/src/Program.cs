using FixLog.Api.Composition;
using FixLog.Api.Configuration;
using FixLog.Api.Logging;

var builder = WebApplication.CreateBuilder(args);

builder.AddStructuredLogging();

builder.Services.AddAppOptions(builder.Configuration);
builder.Services.AddApi();
builder.Services.AddApiDocumentation();
builder.Services.AddAppRateLimiting();
builder.Services.AddAppCors();
builder.Services.AddPersistence();
builder.Services.AddJwtAuthentication();
builder.Services.AddAuth();
builder.Services.AddCustomers();
builder.Services.AddExpenses();
builder.Services.AddReports();

var app = builder.Build();

app.MigrateDatabase();

app.UseMiddleware<CorrelationIdMiddleware>();
// Before the exception handler, so the request event records the final status code of handled errors.
app.UseStructuredRequestLogging();
app.UseExceptionHandler();
app.UseStatusCodePages();
app.MapApiDocumentation();
app.UseConfiguredHttpsRedirection();
app.UseCors();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

public partial class Program;
