namespace FixLog.Api.Features.Reports.GetAll;

public sealed record ListReportsResponse(int Id, int CustomerId, DateTime Date, string Details, bool IsCompleted, bool IsPaid, decimal Cost)
{
    internal static ListReportsResponse From(Report report) =>
        new(report.Id, report.CustomerId, report.Date, report.Details, report.IsCompleted, report.IsPaid, report.Cost);
}
