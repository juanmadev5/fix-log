using FixLog.Api.Shared.Logging;

namespace FixLog.Api.Features.Reports.Dtos;

public abstract record ReportRequest(int CustomerId, DateTime Date, string Details, bool IsCompleted, bool IsPaid, decimal Cost) : ILoggable
{
    public IReadOnlyDictionary<string, object?> ToLogFields() =>
        new Dictionary<string, object?> { [nameof(CustomerId)] = CustomerId };
}
