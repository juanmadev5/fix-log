namespace FixLog.Api.Shared.Errors;

public sealed class ConflictAppException(string code, string message) : AppException(code, message)
{
}
