using FixLog.Api.Features.Customers.Domain;
using FixLog.Api.Features.Customers.Dtos;
using FixLog.Api.Features.Customers.Repositories;
using FixLog.Api.Shared.Pagination;

namespace FixLog.Api.Features.Customers.Services;

public sealed class CustomerService(ICustomerRepository customerRepository) : ICustomerService
{
    public async Task<PagedResponse<CustomerResponse>> ListAsync(int userId, PageRequest pageRequest, CancellationToken ct)
    {
        var totalCount = await customerRepository.CountAsync(userId, ct);
        var customers = await customerRepository.ListAsync(userId, pageRequest, ct);

        return new(customers.Select(CustomerResponse.From).ToList(), pageRequest.Page, pageRequest.PageSize, totalCount);
    }

    public async Task<CustomerResponse> GetAsync(int customerId, int userId, CancellationToken ct) =>
        CustomerResponse.From(await FindOwnedAsync(customerId, userId, ct));

    public async Task<CustomerResponse> CreateAsync(CreateCustomerRequest request, int userId, CancellationToken ct)
    {
        var customer = new Customer
        {
            UserId = userId,
            Name = request.Name,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber
        };
        await customerRepository.AddAsync(customer, ct);

        return CustomerResponse.From(customer);
    }

    public async Task<CustomerResponse> UpdateAsync(int customerId, UpdateCustomerRequest request, int userId, CancellationToken ct)
    {
        var customer = await FindOwnedAsync(customerId, userId, ct);
        customer.Name = request.Name;
        customer.Email = request.Email;
        customer.PhoneNumber = request.PhoneNumber;
        await customerRepository.UpdateAsync(customer, ct);

        return CustomerResponse.From(customer);
    }

    public async Task DeleteAsync(int customerId, int userId, CancellationToken ct)
    {
        var isDeleted = await customerRepository.DeleteAsync(customerId, userId, ct);
        if (!isDeleted) throw new CustomerNotFoundException(customerId);
    }

    private async Task<Customer> FindOwnedAsync(int customerId, int userId, CancellationToken ct) =>
        await customerRepository.FindAsync(customerId, userId, ct) ?? throw new CustomerNotFoundException(customerId);
}
