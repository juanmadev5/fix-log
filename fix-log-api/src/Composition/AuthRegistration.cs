using FixLog.Api.Features.Auth.Repositories;
using FixLog.Api.Features.Auth.Services;
using FixLog.Api.Infrastructure.Authentication;

namespace FixLog.Api.Composition;

public static class AuthRegistration
{
    public static IServiceCollection AddAuth(this IServiceCollection services)
    {
        services.AddSingleton<IPasswordHasher, BcryptPasswordHasher>();
        services.AddSingleton<IAccessTokenIssuer, JwtAccessTokenIssuer>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddFeatureService<IUserService, UserService>();
        services.AddFeatureService<IAccessTokenService, AccessTokenService>();

        return services;
    }
}
