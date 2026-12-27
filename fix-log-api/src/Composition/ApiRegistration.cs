using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using FixLog.Api.Configuration;
using FixLog.Api.ErrorHandling;
using FixLog.Api.Validation;
using FluentValidation;
using Microsoft.Extensions.Options;

namespace FixLog.Api.Composition;

public static class ApiRegistration
{
    public static IServiceCollection AddApi(this IServiceCollection services)
    {
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails(options => options.CustomizeProblemDetails = ProblemDetailsFields.Complete);

        services
            .AddControllers(options =>
            {
                options.Filters.Add<ValidationFilter>();
                // A missing field is a validation error (422), not an unreadable request (400).
                options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
            })
            .ConfigureApiBehaviorOptions(options =>
                options.InvalidModelStateResponseFactory = ProblemDetailsFields.MalformedRequest)
            .AddJsonOptions(options => ConfigureJson(options.JsonSerializerOptions));

        // The OpenAPI schema and the error responses read these options instead of the controllers' ones.
        services.ConfigureHttpJsonOptions(options => ConfigureJson(options.SerializerOptions));

        ValidatorOptions.Global.LanguageManager.Culture = CultureInfo.GetCultureInfo("en");
        services.AddValidatorsFromAssemblyContaining<ValidationFilter>();

        return services;
    }

    public static void UseConfiguredHttpsRedirection(this WebApplication app)
    {
        var httpsRedirectionOptions = app.Services.GetRequiredService<IOptions<HttpsRedirectionOptions>>().Value;
        if (!httpsRedirectionOptions.Enabled) return;

        app.UseHttpsRedirection();
    }

    private static void ConfigureJson(JsonSerializerOptions serializerOptions) =>
        serializerOptions.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseUpper));
}
