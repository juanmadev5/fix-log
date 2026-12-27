using FixLog.Api.Features.Customers.Domain;
using FixLog.Api.Shared.Pagination;

namespace FixLog.Api.Features.Customers.Repositories;

public interface ICustomerRepository
{
    Task<int> CountAsync(int userId, CancellationToken ct);

    Task<IReadOnlyList<Customer>> ListAsync(int userId, PageRequest pageRequest, CancellationToken ct);

    Task<Customer?> FindAsync(int customerId, int userId, CancellationToken ct);

    Task AddAsync(Customer customer, CancellationToken ct);

    /// <summary>Saves the changes made to a customer returned by <see cref="FindAsync"/>.</summary>
    Task UpdateAsync(Customer customer, CancellationToken ct);

    /// <returns><c>false</c> when the user has no such customer.</returns>
    Task<bool> DeleteAsync(int customerId, int userId, CancellationToken ct);
}
