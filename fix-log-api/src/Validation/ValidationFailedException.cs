namespace FixLog.Api.Validation;

public sealed class ValidationFailedException(IReadOnlyList<FieldError> fieldErrors)
    : Exception("Request validation failed.")
{
    public IReadOnlyList<FieldError> FieldErrors { get; } = fieldErrors;
}
