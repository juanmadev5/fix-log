namespace FixLog.Api.Validation;

public sealed record FieldError(string Field, string Code, string Message);
