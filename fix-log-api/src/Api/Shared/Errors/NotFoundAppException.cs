namespace FixLog.Api.Shared.Errors;

public sealed class NotFoundAppException(string code, string message) : AppException(code, message)
{
}
