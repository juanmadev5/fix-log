using FixLog.Api.Features.Auth.Domain;
using FixLog.Api.Features.Auth.Dtos;
using FixLog.Api.Features.Auth.Repositories;

namespace FixLog.Api.Features.Auth.Services;

public sealed class UserService(IUserRepository userRepository, IPasswordHasher passwordHasher) : IUserService
{
    public async Task<UserResponse> CreateAsync(CreateUserRequest request, CancellationToken ct)
    {
        var existingUser = await userRepository.FindByEmailAsync(request.Email, ct);
        if (existingUser is not null) throw new EmailAlreadyRegisteredException();

        var user = new User { Email = request.Email, PasswordHash = passwordHasher.Hash(request.Password) };
        await userRepository.AddAsync(user, ct);

        return UserResponse.From(user);
    }

    public async Task<UserResponse> GetAsync(int userId, int currentUserId, CancellationToken ct)
    {
        if (userId != currentUserId) throw new UserNotFoundException(userId);

        var user = await userRepository.FindAsync(userId, ct) ?? throw new UserNotFoundException(userId);

        return UserResponse.From(user);
    }
}
