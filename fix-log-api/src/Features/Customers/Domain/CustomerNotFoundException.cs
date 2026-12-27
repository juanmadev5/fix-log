namespace FixLog.Api.Features.Customers.Domain;

public sealed class CustomerNotFoundException(int customerId) : Exception($"Customer {customerId} was not found.");
