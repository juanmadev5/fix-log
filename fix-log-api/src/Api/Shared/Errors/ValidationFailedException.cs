namespace FixLog.Api.Shared.Errors;

public sealed record FieldError(string Field, string Message);

public sealed class ValidationFailedException(IReadOnlyList<FieldError> errors)
    : AppException("VALIDATION_FAILED", "The request contains invalid fields.")
{
    public IReadOnlyList<FieldError> Errors { get; } = errors;
}
