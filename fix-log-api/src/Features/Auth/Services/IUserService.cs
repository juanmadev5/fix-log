using FixLog.Api.Features.Auth.Dtos;

namespace FixLog.Api.Features.Auth.Services;

public interface IUserService
{
    Task<UserResponse> CreateAsync(CreateUserRequest request, CancellationToken ct);

    Task<UserResponse> GetAsync(int userId, int currentUserId, CancellationToken ct);
}
