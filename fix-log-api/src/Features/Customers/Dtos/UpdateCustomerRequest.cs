namespace FixLog.Api.Features.Customers.Dtos;

public sealed record UpdateCustomerRequest(string Name, string Email, string PhoneNumber)
    : CustomerRequest(Name, Email, PhoneNumber);
