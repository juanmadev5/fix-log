using FixLog.Api.Features.Customers.Domain;
using FixLog.Api.Features.Reports.Domain;
using FixLog.Api.Shared.Pagination;

namespace FixLog.Api.Features.Reports.Repositories;

public interface IReportRepository
{
    Task<int> CountAsync(int userId, int? customerId, CancellationToken ct);

    Task<IReadOnlyList<Report>> ListAsync(int userId, int? customerId, PageRequest pageRequest, CancellationToken ct);

    Task<Report?> FindAsync(int reportId, int userId, CancellationToken ct);

    /// <exception cref="CustomerNotFoundException">The customer was deleted before the report was saved.</exception>
    Task AddAsync(Report report, CancellationToken ct);

    /// <summary>Saves the changes made to a report returned by <see cref="FindAsync"/>.</summary>
    /// <exception cref="CustomerNotFoundException">The customer was deleted before the report was saved.</exception>
    Task UpdateAsync(Report report, CancellationToken ct);

    /// <returns><c>false</c> when the user has no such report.</returns>
    Task<bool> DeleteAsync(int reportId, int userId, CancellationToken ct);
}
