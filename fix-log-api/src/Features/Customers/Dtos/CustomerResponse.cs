using FixLog.Api.Features.Customers.Domain;
using FixLog.Api.Shared.Logging;

namespace FixLog.Api.Features.Customers.Dtos;

public sealed record CustomerResponse(int Id, string Name, string Email, string PhoneNumber) : ILoggable
{
    public static CustomerResponse From(Customer customer) =>
        new(customer.Id, customer.Name, customer.Email, customer.PhoneNumber);

    public IReadOnlyDictionary<string, object?> ToLogFields() =>
        new Dictionary<string, object?> { [nameof(Id)] = Id };
}
