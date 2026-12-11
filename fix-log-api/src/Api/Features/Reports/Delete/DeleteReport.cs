using FixLog.Api.Persistence;
using FixLog.Api.Shared.Errors;
using Microsoft.EntityFrameworkCore;

namespace FixLog.Api.Features.Reports.Delete;

public sealed class DeleteReport(AppDbContext db, ILogger<DeleteReport> logger)
{
    public async Task ExecuteAsync(int id, int userId, CancellationToken ct)
    {
        var deleted = await db.Reports.Where(report => report.Id == id && report.UserId == userId).ExecuteDeleteAsync(ct);
        if (deleted == 0)
            throw new NotFoundAppException("REPORT_NOT_FOUND", $"Report {id} was not found.");
        logger.LogInformation("Report {ReportId} deleted for user {UserId}", id, userId);
    }
}
