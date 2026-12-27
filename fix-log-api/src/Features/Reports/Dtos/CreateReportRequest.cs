namespace FixLog.Api.Features.Reports.Dtos;

public sealed record CreateReportRequest(int CustomerId, DateTime Date, string Details, bool IsCompleted, bool IsPaid, decimal Cost)
    : ReportRequest(CustomerId, Date, Details, IsCompleted, IsPaid, Cost);
