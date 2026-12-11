namespace FixLog.Api.Features.Reports.Create;

public sealed record CreateReportRequest(int CustomerId, DateTime Date, string Details, bool IsCompleted, bool IsPaid, decimal Cost) : IReportInput;

public sealed class CreateReportRequestValidator : ReportInputValidator<CreateReportRequest>;
