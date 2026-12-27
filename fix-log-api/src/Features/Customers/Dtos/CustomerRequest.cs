namespace FixLog.Api.Features.Customers.Dtos;

public abstract record CustomerRequest(string Name, string Email, string PhoneNumber);
