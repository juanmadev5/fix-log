namespace FixLog.Api.Composition;

public static class ApiDocumentationRegistration
{
    public static IServiceCollection AddApiDocumentation(this IServiceCollection services) =>
        services.AddOpenApi("v1");

    public static void MapApiDocumentation(this WebApplication app)
    {
        if (!app.Environment.IsDevelopment()) return;

        app.MapOpenApi();
        app.UseSwaggerUI(options => options.SwaggerEndpoint("../openapi/v1.json", "API v1"));
    }
}
