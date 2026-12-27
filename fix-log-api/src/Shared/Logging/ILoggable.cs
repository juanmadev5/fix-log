namespace FixLog.Api.Shared.Logging;

/// <summary>Implemented by the requests and responses that expose fields to the operation log.</summary>
public interface ILoggable
{
    /// <summary>Returns only the fields that are safe to log: never credentials or personal data.</summary>
    IReadOnlyDictionary<string, object?> ToLogFields();
}
