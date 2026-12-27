using FixLog.Api.Features.Reports.Dtos;
using FixLog.Api.Shared.Pagination;

namespace FixLog.Api.Features.Reports.Services;

public interface IReportService
{
    Task<PagedResponse<ReportResponse>> ListAsync(int userId, ListReportsRequest filter, PageRequest pageRequest, CancellationToken ct);

    Task<ReportResponse> GetAsync(int reportId, int userId, CancellationToken ct);

    Task<ReportResponse> CreateAsync(CreateReportRequest request, int userId, CancellationToken ct);

    Task<ReportResponse> UpdateAsync(int reportId, UpdateReportRequest request, int userId, CancellationToken ct);

    Task DeleteAsync(int reportId, int userId, CancellationToken ct);
}
