namespace FixLog.Api.Features.Customers.Edit;

public sealed record UpdateCustomerRequest(string Name, string Email, string PhoneNumber) : ICustomerInput;

public sealed class UpdateCustomerRequestValidator : CustomerInputValidator<UpdateCustomerRequest>;
