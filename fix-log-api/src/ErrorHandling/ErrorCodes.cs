namespace FixLog.Api.ErrorHandling;

public static class ErrorCodes
{
    public const string ValidationFailed = "VALIDATION_FAILED";
    public const string InvalidCredentials = "INVALID_CREDENTIALS";
    public const string EmailAlreadyRegistered = "EMAIL_ALREADY_REGISTERED";
    public const string UserNotFound = "USER_NOT_FOUND";
    public const string CustomerNotFound = "CUSTOMER_NOT_FOUND";
    public const string ExpenseNotFound = "EXPENSE_NOT_FOUND";
    public const string ReportNotFound = "REPORT_NOT_FOUND";
    public const string MalformedRequest = "MALFORMED_REQUEST";
    public const string AuthenticationRequired = "AUTHENTICATION_REQUIRED";
    public const string AccessDenied = "ACCESS_DENIED";
    public const string ResourceNotFound = "RESOURCE_NOT_FOUND";
    public const string MethodNotAllowed = "METHOD_NOT_ALLOWED";
    public const string UnsupportedMediaType = "UNSUPPORTED_MEDIA_TYPE";
    public const string TooManyRequests = "TOO_MANY_REQUESTS";
    public const string RequestRejected = "REQUEST_REJECTED";
    public const string InternalServerError = "INTERNAL_SERVER_ERROR";

    /// <summary>Code of an error the framework answers by itself, which only carries a status.</summary>
    public static string FromStatus(int? statusCode) => statusCode switch
    {
        StatusCodes.Status400BadRequest => MalformedRequest,
        StatusCodes.Status401Unauthorized => AuthenticationRequired,
        StatusCodes.Status403Forbidden => AccessDenied,
        StatusCodes.Status404NotFound => ResourceNotFound,
        StatusCodes.Status405MethodNotAllowed => MethodNotAllowed,
        StatusCodes.Status415UnsupportedMediaType => UnsupportedMediaType,
        StatusCodes.Status429TooManyRequests => TooManyRequests,
        >= StatusCodes.Status400BadRequest and < StatusCodes.Status500InternalServerError => RequestRejected,
        _ => InternalServerError,
    };
}
