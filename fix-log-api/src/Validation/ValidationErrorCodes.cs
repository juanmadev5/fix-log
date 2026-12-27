namespace FixLog.Api.Validation;

/// <summary>Stable codes of the per-field errors, derived from the rule that failed.</summary>
public static class ValidationErrorCodes
{
    public const string Required = "REQUIRED";
    public const string InvalidEmail = "INVALID_EMAIL";
    public const string TooShort = "TOO_SHORT";
    public const string TooLong = "TOO_LONG";
    public const string OutOfRange = "OUT_OF_RANGE";
    public const string InvalidValue = "INVALID_VALUE";

    public static string FromRule(string validatorName) => validatorName switch
    {
        "NotEmptyValidator" => Required,
        "EmailValidator" => InvalidEmail,
        "MinimumLengthValidator" => TooShort,
        "MaximumLengthValidator" => TooLong,
        "InclusiveBetweenValidator" => OutOfRange,
        _ => InvalidValue,
    };
}
