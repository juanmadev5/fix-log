using FixLog.Api.Features.Reports.Domain;
using FixLog.Api.Shared.Logging;

namespace FixLog.Api.Features.Reports.Dtos;

public sealed record ReportResponse(int Id, int CustomerId, DateTime Date, string Details, bool IsCompleted, bool IsPaid, decimal Cost) : ILoggable
{
    public static ReportResponse From(Report report) =>
        new(report.Id, report.CustomerId, report.Date, report.Details, report.IsCompleted, report.IsPaid, report.Cost);

    public IReadOnlyDictionary<string, object?> ToLogFields() =>
        new Dictionary<string, object?> { [nameof(Id)] = Id };
}
