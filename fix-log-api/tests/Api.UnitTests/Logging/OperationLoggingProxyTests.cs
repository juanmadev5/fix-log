using FixLog.Api.Features.Auth.Domain;
using FixLog.Api.Features.Auth.Dtos;
using FixLog.Api.Features.Auth.Services;
using FixLog.Api.Logging;
using Microsoft.Extensions.Logging;
using Moq;

namespace Api.UnitTests.Logging;

public sealed class OperationLoggingProxyTests
{
    private const string Password = "Password123!";
    private const string Token = "signed-token";

    private readonly Mock<IAccessTokenService> _accessTokenService = new();
    private readonly RecordingLogger _logger = new();
    private readonly IAccessTokenService _loggedService;

    public OperationLoggingProxyTests()
    {
        _loggedService = OperationLoggingProxy<IAccessTokenService>.Wrap(_accessTokenService.Object, _logger);
    }

    [Fact]
    public async Task Given_RequestWithCredentials_When_OperationSucceeds_Then_LogsItWithoutSecrets()
    {
        // Given
        var request = new CreateAccessTokenRequest("ana@example.test", Password);
        _accessTokenService
            .Setup(service => service.CreateAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AccessTokenResponse(Token, request.Email));

        // When
        var accessToken = await _loggedService.CreateAsync(request, TestContext.Current.CancellationToken);

        // Then
        Assert.Equal(Token, accessToken.Token);
        Assert.Collection(
            _logger.Messages,
            started => Assert.Contains("CreateAsync started", started),
            succeeded => Assert.Contains("CreateAsync succeeded", succeeded));
        Assert.All(_logger.Messages, message =>
        {
            Assert.DoesNotContain(Password, message);
            Assert.DoesNotContain(Token, message);
            Assert.DoesNotContain(request.Email, message);
        });
    }

    [Fact]
    public async Task Given_FailingOperation_When_CallingIt_Then_LogsFailureAndKeepsException()
    {
        // Given
        var request = new CreateAccessTokenRequest("ana@example.test", Password);
        _accessTokenService
            .Setup(service => service.CreateAsync(request, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidCredentialsException());

        // When
        var act = () => _loggedService.CreateAsync(request, TestContext.Current.CancellationToken);

        // Then
        await Assert.ThrowsAsync<InvalidCredentialsException>(act);
        Assert.Contains(_logger.Messages, message =>
            message.Contains("CreateAsync failed") && message.Contains(nameof(InvalidCredentialsException)));
    }

    private sealed class RecordingLogger : ILogger
    {
        public List<string> Messages { get; } = [];

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) =>
            Messages.Add(formatter(state, exception));
    }
}
