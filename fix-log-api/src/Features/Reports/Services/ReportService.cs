using FixLog.Api.Features.Customers.Services;
using FixLog.Api.Features.Reports.Domain;
using FixLog.Api.Features.Reports.Dtos;
using FixLog.Api.Features.Reports.Repositories;
using FixLog.Api.Shared.Pagination;

namespace FixLog.Api.Features.Reports.Services;

public sealed class ReportService(IReportRepository reportRepository, ICustomerService customerService) : IReportService
{
    public async Task<PagedResponse<ReportResponse>> ListAsync(int userId, ListReportsRequest filter, PageRequest pageRequest, CancellationToken ct)
    {
        var totalCount = await reportRepository.CountAsync(userId, filter.CustomerId, ct);
        var reports = await reportRepository.ListAsync(userId, filter.CustomerId, pageRequest, ct);

        return new(reports.Select(ReportResponse.From).ToList(), pageRequest.Page, pageRequest.PageSize, totalCount);
    }

    public async Task<ReportResponse> GetAsync(int reportId, int userId, CancellationToken ct) =>
        ReportResponse.From(await FindOwnedAsync(reportId, userId, ct));

    public async Task<ReportResponse> CreateAsync(CreateReportRequest request, int userId, CancellationToken ct)
    {
        await EnsureCustomerIsOwnedAsync(request.CustomerId, userId, ct);

        var report = new Report
        {
            UserId = userId,
            CustomerId = request.CustomerId,
            Date = ToUtc(request.Date),
            Details = request.Details,
            IsCompleted = request.IsCompleted,
            IsPaid = request.IsPaid,
            Cost = request.Cost
        };
        await reportRepository.AddAsync(report, ct);

        return ReportResponse.From(report);
    }

    public async Task<ReportResponse> UpdateAsync(int reportId, UpdateReportRequest request, int userId, CancellationToken ct)
    {
        await EnsureCustomerIsOwnedAsync(request.CustomerId, userId, ct);

        var report = await FindOwnedAsync(reportId, userId, ct);
        report.CustomerId = request.CustomerId;
        report.Date = ToUtc(request.Date);
        report.Details = request.Details;
        report.IsCompleted = request.IsCompleted;
        report.IsPaid = request.IsPaid;
        report.Cost = request.Cost;
        await reportRepository.UpdateAsync(report, ct);

        return ReportResponse.From(report);
    }

    public async Task DeleteAsync(int reportId, int userId, CancellationToken ct)
    {
        var isDeleted = await reportRepository.DeleteAsync(reportId, userId, ct);
        if (!isDeleted) throw new ReportNotFoundException(reportId);
    }

    private async Task<Report> FindOwnedAsync(int reportId, int userId, CancellationToken ct) =>
        await reportRepository.FindAsync(reportId, userId, ct) ?? throw new ReportNotFoundException(reportId);

    // The customer's service rejects a customer of another user.
    private Task EnsureCustomerIsOwnedAsync(int customerId, int userId, CancellationToken ct) =>
        customerService.GetAsync(customerId, userId, ct);

    // A date without an offset is already UTC in this API's contract.
    private static DateTime ToUtc(DateTime date)
    {
        if (date.Kind == DateTimeKind.Unspecified) return DateTime.SpecifyKind(date, DateTimeKind.Utc);

        return date.ToUniversalTime();
    }
}
