using FixLog.Api.Features.Auth.Domain;

namespace FixLog.Api.Features.Auth.Services;

public interface IAccessTokenIssuer
{
    string Issue(User user);
}
