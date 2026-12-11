namespace FixLog.Api.Features.Customers.Create;

public sealed record CreateCustomerRequest(string Name, string Email, string PhoneNumber) : ICustomerInput;

public sealed class CreateCustomerRequestValidator : CustomerInputValidator<CreateCustomerRequest>;
