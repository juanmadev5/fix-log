namespace FixLog.Api.Features.Reports.Edit;

public sealed record UpdateReportResponse(int Id, int CustomerId, DateTime Date, string Details, bool IsCompleted, bool IsPaid, decimal Cost)
{
    internal static UpdateReportResponse From(Report report) =>
        new(report.Id, report.CustomerId, report.Date, report.Details, report.IsCompleted, report.IsPaid, report.Cost);
}
