using FixLog.Api.Features.Auth.Domain;
using FixLog.Api.Shared.Logging;

namespace FixLog.Api.Features.Auth.Dtos;

public sealed record UserResponse(int Id, string Email) : ILoggable
{
    public static UserResponse From(User user) => new(user.Id, user.Email);

    public IReadOnlyDictionary<string, object?> ToLogFields() =>
        new Dictionary<string, object?> { [nameof(Id)] = Id };
}
