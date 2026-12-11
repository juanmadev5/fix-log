using FixLog.Api.Features.Reports;

namespace FixLog.Api.Features.Customers;

public sealed record CustomerReportResponse(int Id, int CustomerId, DateTime Date, string Details, bool IsCompleted, bool IsPaid, decimal Cost)
{
    internal static CustomerReportResponse From(Report report) =>
        new(report.Id, report.CustomerId, report.Date, report.Details, report.IsCompleted, report.IsPaid, report.Cost);
}
