using System.Diagnostics;
using System.Reflection;
using FixLog.Api.Shared.Logging;

namespace FixLog.Api.Logging;

/// <summary>
/// Wraps a feature service and logs the start, outcome, and duration of each operation.
/// Only identifiers and the fields an <see cref="ILoggable"/> exposes reach the log.
/// </summary>
public class OperationLoggingProxy<TService> : DispatchProxy
    where TService : class
{
    private static readonly MethodInfo LogTaskWithResultMethod = typeof(OperationLoggingProxy<TService>)
        .GetMethod(nameof(LogTaskWithResultAsync), BindingFlags.Instance | BindingFlags.NonPublic)!;

    private TService _service = null!;
    private ILogger _logger = null!;

    public static TService Wrap(TService service, ILogger logger)
    {
        var wrappedService = Create<TService, OperationLoggingProxy<TService>>();
        var proxy = (OperationLoggingProxy<TService>)(object)wrappedService;
        proxy._service = service;
        proxy._logger = logger;

        return wrappedService;
    }

    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        ArgumentNullException.ThrowIfNull(targetMethod);

        var operation = $"{_service.GetType().Name}.{targetMethod.Name}";
        _logger.LogInformation("Operation {Operation} started with {@Arguments}", operation, LoggableArguments(targetMethod, args));

        var startedAt = Stopwatch.GetTimestamp();
        var returned = targetMethod.Invoke(_service, BindingFlags.DoNotWrapExceptions, null, args, null);
        if (returned is not Task task)
        {
            throw new InvalidOperationException($"{operation} must return a task.");
        }

        if (!targetMethod.ReturnType.IsGenericType) return LogTaskAsync(task, operation, startedAt);

        return LogTaskWithResultMethod
            .MakeGenericMethod(targetMethod.ReturnType.GetGenericArguments())
            .Invoke(this, [task, operation, startedAt]);
    }

    private async Task LogTaskAsync(Task task, string operation, long startedAt)
    {
        await LogFailureOfAsync(task, operation, startedAt);
        LogSuccess(operation, startedAt, null);
    }

    private async Task<TResult> LogTaskWithResultAsync<TResult>(Task<TResult> task, string operation, long startedAt)
    {
        await LogFailureOfAsync(task, operation, startedAt);
        var operationResult = await task;
        LogSuccess(operation, startedAt, (operationResult as ILoggable)?.ToLogFields());

        return operationResult;
    }

    private async Task LogFailureOfAsync(Task task, string operation, long startedAt)
    {
        try
        {
            await task;
        }
        catch (Exception exception)
        {
            LogFailure(operation, startedAt, exception);
            throw;
        }
    }

    private void LogSuccess(string operation, long startedAt, IReadOnlyDictionary<string, object?>? resultFields) =>
        _logger.LogInformation(
            "Operation {Operation} succeeded in {DurationMs} ms with {@Result}", operation, DurationMs(startedAt), resultFields);

    private void LogFailure(string operation, long startedAt, Exception exception) =>
        _logger.LogWarning(
            "Operation {Operation} failed in {DurationMs} ms with {ExceptionType}", operation, DurationMs(startedAt), exception.GetType().Name);

    private static double DurationMs(long startedAt) => Stopwatch.GetElapsedTime(startedAt).TotalMilliseconds;

    private static Dictionary<string, object?> LoggableArguments(MethodInfo method, object?[]? arguments)
    {
        var loggableArguments = new Dictionary<string, object?>();
        foreach (var (parameter, argument) in method.GetParameters().Zip(arguments ?? []))
        {
            if (argument is int identifier) loggableArguments[parameter.Name!] = identifier;
            if (argument is ILoggable loggable) loggableArguments[parameter.Name!] = loggable.ToLogFields();
        }

        return loggableArguments;
    }
}
