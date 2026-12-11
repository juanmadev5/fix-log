namespace FixLog.Api.Features.Reports.GetById;

public sealed record GetReportResponse(int Id, int CustomerId, DateTime Date, string Details, bool IsCompleted, bool IsPaid, decimal Cost)
{
    internal static GetReportResponse From(Report report) =>
        new(report.Id, report.CustomerId, report.Date, report.Details, report.IsCompleted, report.IsPaid, report.Cost);
}
