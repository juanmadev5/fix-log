using FixLog.Api.Features.Customers.Dtos;
using FixLog.Api.Shared.Pagination;

namespace FixLog.Api.Features.Customers.Services;

public interface ICustomerService
{
    Task<PagedResponse<CustomerResponse>> ListAsync(int userId, PageRequest pageRequest, CancellationToken ct);

    Task<CustomerResponse> GetAsync(int customerId, int userId, CancellationToken ct);

    Task<CustomerResponse> CreateAsync(CreateCustomerRequest request, int userId, CancellationToken ct);

    Task<CustomerResponse> UpdateAsync(int customerId, UpdateCustomerRequest request, int userId, CancellationToken ct);

    Task DeleteAsync(int customerId, int userId, CancellationToken ct);
}
