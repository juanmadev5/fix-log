namespace FixLog.Api.Features.Reports.Edit;

public sealed record UpdateReportRequest(int CustomerId, DateTime Date, string Details, bool IsCompleted, bool IsPaid, decimal Cost) : IReportInput;

public sealed class UpdateReportRequestValidator : ReportInputValidator<UpdateReportRequest>;
