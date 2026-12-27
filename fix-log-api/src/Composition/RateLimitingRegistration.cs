using Microsoft.AspNetCore.RateLimiting;

namespace FixLog.Api.Composition;

public static class RateLimitingRegistration
{
    public const string UsersPolicy = "users";
    public const string AccessTokensPolicy = "access-tokens";

    private const int PermitLimit = 5;
    private static readonly TimeSpan Window = TimeSpan.FromMinutes(1);

    public static IServiceCollection AddAppRateLimiting(this IServiceCollection services) =>
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            AddFixedWindow(options, UsersPolicy);
            AddFixedWindow(options, AccessTokensPolicy);
        });

    private static void AddFixedWindow(RateLimiterOptions options, string policyName) =>
        options.AddFixedWindowLimiter(policyName, limiterOptions =>
        {
            limiterOptions.PermitLimit = PermitLimit;
            limiterOptions.Window = Window;
            limiterOptions.QueueLimit = 0;
        });
}
