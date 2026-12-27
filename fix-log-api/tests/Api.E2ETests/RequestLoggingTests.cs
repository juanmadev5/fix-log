using System.Collections.Concurrent;
using System.Net;
using Microsoft.Extensions.DependencyInjection;
using Serilog.Core;
using Serilog.Events;

namespace Api.E2ETests;

public sealed class RequestLoggingTests(ApiFixture fixture) : IClassFixture<ApiFixture>
{
    private const string CorrelationId = "request-logging-test";
    private static readonly TimeSpan EventTimeout = TimeSpan.FromSeconds(5);

    [Theory]
    [InlineData("/api/v1/customers", HttpStatusCode.OK)]
    [InlineData("/api/v1/customers/999999", HttpStatusCode.NotFound)]
    public async Task Given_AuthenticatedRequest_When_Completed_Then_LogsOneStructuredRequestEvent(
        string path, HttpStatusCode expectedStatus)
    {
        // Given
        var sink = new CapturingSink();
        using var api = fixture.CreateApi().WithWebHostBuilder(builder =>
            builder.ConfigureServices(services => services.AddSingleton<ILogEventSink>(sink)));
        using var client = await api.RegisterAsync();
        using var request = new HttpRequestMessage(HttpMethod.Get, path);
        request.Headers.Add("X-Correlation-Id", CorrelationId);

        // When
        using var response = await client.SendAsync(request, TestContext.Current.CancellationToken);

        // Then
        Assert.Equal(expectedStatus, response.StatusCode);
        // Elapsed is only on the request-completion event; other events of the same request
        // (e.g. GlobalExceptionHandler's warning) also carry RequestPath and CorrelationId.
        var logEvent = await sink.WaitForAsync(candidate =>
            candidate.Properties.ContainsKey("Elapsed")
            && PropertyValue(candidate, "RequestPath") as string == path
            && PropertyValue(candidate, "CorrelationId") as string == CorrelationId, EventTimeout);
        Assert.Equal("GET", PropertyValue(logEvent, "RequestMethod"));
        Assert.Equal((int)expectedStatus, PropertyValue(logEvent, "StatusCode"));
        Assert.IsType<int>(PropertyValue(logEvent, "UserId"));
        Assert.Equal("fix-log-api", PropertyValue(logEvent, "Application"));
    }

    private static object? PropertyValue(LogEvent logEvent, string property)
    {
        if (logEvent.Properties.TryGetValue(property, out var value) && value is ScalarValue scalar)
        {
            return scalar.Value;
        }

        return null;
    }

    private sealed class CapturingSink : ILogEventSink
    {
        private readonly ConcurrentQueue<LogEvent> _events = new();

        public void Emit(LogEvent logEvent) => _events.Enqueue(logEvent);

        // The request event is written after the response is handed to the client, so wait for it.
        public async Task<LogEvent> WaitForAsync(Func<LogEvent, bool> predicate, TimeSpan timeout)
        {
            var deadline = DateTime.UtcNow + timeout;
            while (DateTime.UtcNow < deadline)
            {
                var match = _events.FirstOrDefault(predicate);
                if (match != null) return match;
                await Task.Delay(TimeSpan.FromMilliseconds(20), TestContext.Current.CancellationToken);
            }

            var captured = string.Join(Environment.NewLine, _events.Select(logEvent =>
                $"{logEvent.Level} {logEvent.RenderMessage()} [{string.Join(", ", logEvent.Properties.Keys)}]"));
            throw new TimeoutException($"No matching log event within {timeout}. Captured:{Environment.NewLine}{captured}");
        }
    }
}
