using FixLog.Api.Features.Auth.Domain;
using FixLog.Api.Features.Auth.Repositories;
using FixLog.Api.Features.Auth.Services;
using Moq;

namespace Api.UnitTests.Features.Auth;

public sealed class UserServiceTests
{
    [Fact]
    public async Task Given_AnotherUsersAccount_When_ReadingIt_Then_HidesIt()
    {
        // Given
        const int accountId = 1;
        const int currentUserId = 2;
        var userRepository = new Mock<IUserRepository>();
        userRepository
            .Setup(repository => repository.FindAsync(accountId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new User { Id = accountId, Email = "ana@example.test", PasswordHash = "stored-hash" });
        var service = new UserService(userRepository.Object, Mock.Of<IPasswordHasher>());

        // When
        var act = () => service.GetAsync(accountId, currentUserId, TestContext.Current.CancellationToken);

        // Then
        await Assert.ThrowsAsync<UserNotFoundException>(act);
    }
}
