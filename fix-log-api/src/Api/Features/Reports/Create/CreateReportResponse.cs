namespace FixLog.Api.Features.Reports.Create;

public sealed record CreateReportResponse(int Id, int CustomerId, DateTime Date, string Details, bool IsCompleted, bool IsPaid, decimal Cost)
{
    internal static CreateReportResponse From(Report report) =>
        new(report.Id, report.CustomerId, report.Date, report.Details, report.IsCompleted, report.IsPaid, report.Cost);
}
