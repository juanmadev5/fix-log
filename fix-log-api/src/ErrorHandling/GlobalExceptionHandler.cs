using FixLog.Api.Features.Auth.Domain;
using FixLog.Api.Features.Customers.Domain;
using FixLog.Api.Features.Expenses.Domain;
using FixLog.Api.Features.Reports.Domain;
using FixLog.Api.Validation;
using Microsoft.AspNetCore.Diagnostics;

namespace FixLog.Api.ErrorHandling;

/// <summary>Maps every unhandled exception to a single RFC 7807 response shape.</summary>
public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    private const string UnexpectedErrorDetail = "An unexpected error occurred.";

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (statusCode, code) = MapException(exception);
        var detail = exception.Message;

        if (statusCode == StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Unhandled exception for {Method} {Path}", httpContext.Request.Method, httpContext.Request.Path);
            detail = UnexpectedErrorDetail;
        }
        else
        {
            logger.LogWarning(
                "Handled {Code} for {Method} {Path}: {Detail}", code, httpContext.Request.Method, httpContext.Request.Path, detail);
        }

        await Results
            .Problem(detail, statusCode: statusCode, extensions: BuildExtensions(code, exception))
            .ExecuteAsync(httpContext);

        return true;
    }

    private static Dictionary<string, object?> BuildExtensions(string code, Exception exception)
    {
        var extensions = new Dictionary<string, object?> { [ProblemDetailsFields.Code] = code };
        if (exception is not ValidationFailedException validationFailed) return extensions;

        extensions[ProblemDetailsFields.FieldErrors] =
            validationFailed.FieldErrors.ToDictionary(fieldError => fieldError.Field, fieldError => fieldError.Message);
        extensions[ProblemDetailsFields.FieldErrorCodes] =
            validationFailed.FieldErrors.ToDictionary(fieldError => fieldError.Field, fieldError => fieldError.Code);

        return extensions;
    }

    private static (int StatusCode, string Code) MapException(Exception exception) => exception switch
    {
        ValidationFailedException => (StatusCodes.Status422UnprocessableEntity, ErrorCodes.ValidationFailed),
        InvalidCredentialsException => (StatusCodes.Status401Unauthorized, ErrorCodes.InvalidCredentials),
        EmailAlreadyRegisteredException => (StatusCodes.Status409Conflict, ErrorCodes.EmailAlreadyRegistered),
        UserNotFoundException => (StatusCodes.Status404NotFound, ErrorCodes.UserNotFound),
        CustomerNotFoundException => (StatusCodes.Status404NotFound, ErrorCodes.CustomerNotFound),
        ExpenseNotFoundException => (StatusCodes.Status404NotFound, ErrorCodes.ExpenseNotFound),
        ReportNotFoundException => (StatusCodes.Status404NotFound, ErrorCodes.ReportNotFound),
        _ => (StatusCodes.Status500InternalServerError, ErrorCodes.InternalServerError),
    };
}
