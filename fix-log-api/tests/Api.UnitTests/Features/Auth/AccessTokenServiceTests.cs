using FixLog.Api.Features.Auth.Domain;
using FixLog.Api.Features.Auth.Dtos;
using FixLog.Api.Features.Auth.Repositories;
using FixLog.Api.Features.Auth.Services;
using Moq;

namespace Api.UnitTests.Features.Auth;

public sealed class AccessTokenServiceTests
{
    private const string Email = "ana@example.test";
    private const string Password = "Password123!";
    private const string PasswordHash = "stored-hash";
    private const string Token = "signed-token";

    private readonly Mock<IUserRepository> _userRepository = new();
    private readonly Mock<IPasswordHasher> _passwordHasher = new();
    private readonly Mock<IAccessTokenIssuer> _accessTokenIssuer = new();
    private readonly AccessTokenService _service;

    public AccessTokenServiceTests()
    {
        _service = new AccessTokenService(_userRepository.Object, _passwordHasher.Object, _accessTokenIssuer.Object);
    }

    [Fact]
    public async Task Given_RegisteredUser_When_PasswordMatches_Then_ReturnsAccessToken()
    {
        // Given
        var user = GivenRegisteredUser();
        _passwordHasher.Setup(hasher => hasher.Verify(Password, PasswordHash)).Returns(true);
        _accessTokenIssuer.Setup(issuer => issuer.Issue(user)).Returns(Token);

        // When
        var accessToken = await _service.CreateAsync(
            new CreateAccessTokenRequest(Email, Password), TestContext.Current.CancellationToken);

        // Then
        Assert.Equal(new AccessTokenResponse(Token, Email), accessToken);
    }

    [Fact]
    public async Task Given_RegisteredUser_When_PasswordDoesNotMatch_Then_RejectsCredentials()
    {
        // Given
        GivenRegisteredUser();
        _passwordHasher.Setup(hasher => hasher.Verify(Password, PasswordHash)).Returns(false);

        // When
        var act = () => _service.CreateAsync(
            new CreateAccessTokenRequest(Email, Password), TestContext.Current.CancellationToken);

        // Then
        await Assert.ThrowsAsync<InvalidCredentialsException>(act);
        _accessTokenIssuer.Verify(issuer => issuer.Issue(It.IsAny<User>()), Times.Never);
    }

    private User GivenRegisteredUser()
    {
        var user = new User { Id = 1, Email = Email, PasswordHash = PasswordHash };
        _userRepository
            .Setup(repository => repository.FindByEmailAsync(Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        return user;
    }
}
