namespace FixLog.Api.Features.Reports.Domain;

public sealed class ReportNotFoundException(int reportId) : Exception($"Report {reportId} was not found.");
