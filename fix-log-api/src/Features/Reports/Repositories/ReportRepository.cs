using FixLog.Api.Features.Customers.Domain;
using FixLog.Api.Features.Reports.Domain;
using FixLog.Api.Persistence;
using FixLog.Api.Shared.Pagination;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace FixLog.Api.Features.Reports.Repositories;

public sealed class ReportRepository(AppDbContext dbContext) : IReportRepository
{
    private const string CustomerForeignKeyName = "reports_customer_id_fkey";

    public Task<int> CountAsync(int userId, int? customerId, CancellationToken ct) =>
        FilteredReports(userId, customerId).CountAsync(ct);

    public Task<IReadOnlyList<Report>> ListAsync(int userId, int? customerId, PageRequest pageRequest, CancellationToken ct) =>
        FilteredReports(userId, customerId)
            .OrderBy(report => report.Id)
            .ToPageAsync(pageRequest, ct);

    public Task<Report?> FindAsync(int reportId, int userId, CancellationToken ct) =>
        dbContext.Reports.FirstOrDefaultAsync(report => report.Id == reportId && report.UserId == userId, ct);

    public Task AddAsync(Report report, CancellationToken ct)
    {
        dbContext.Reports.Add(report);
        return SaveAsync(report, ct);
    }

    public Task UpdateAsync(Report report, CancellationToken ct) => SaveAsync(report, ct);

    public async Task<bool> DeleteAsync(int reportId, int userId, CancellationToken ct)
    {
        var deletedCount = await dbContext.Reports
            .Where(report => report.Id == reportId && report.UserId == userId)
            .ExecuteDeleteAsync(ct);

        return deletedCount > 0;
    }

    private IQueryable<Report> FilteredReports(int userId, int? customerId)
    {
        var ownedReports = dbContext.Reports.AsNoTracking().Where(report => report.UserId == userId);
        if (customerId is null) return ownedReports;

        return ownedReports.Where(report => report.CustomerId == customerId);
    }

    private async Task SaveAsync(Report report, CancellationToken ct)
    {
        try
        {
            await dbContext.SaveChangesAsync(ct);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.ForeignKeyViolation,
            ConstraintName: CustomerForeignKeyName
        })
        {
            throw new CustomerNotFoundException(report.CustomerId);
        }
    }
}
