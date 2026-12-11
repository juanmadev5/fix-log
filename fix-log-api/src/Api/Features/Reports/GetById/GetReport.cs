using FixLog.Api.Persistence;
using FixLog.Api.Shared.Errors;
using Microsoft.EntityFrameworkCore;

namespace FixLog.Api.Features.Reports.GetById;

public sealed class GetReport(AppDbContext db)
{
    public async Task<GetReportResponse> ExecuteAsync(int id, int userId, CancellationToken ct)
    {
        var report = await db.Reports.AsNoTracking()
            .FirstOrDefaultAsync(report => report.Id == id && report.UserId == userId, ct)
            ?? throw new NotFoundAppException("REPORT_NOT_FOUND", $"Report {id} was not found.");
        return GetReportResponse.From(report);
    }
}
