namespace FixLog.Api.Features.Customers.Create;

public sealed record CreateCustomerResponse(int Id, string Name, string Email, string PhoneNumber, List<CustomerReportResponse> Reports)
{
    internal static CreateCustomerResponse From(Customer customer) =>
        new(customer.Id, customer.Name, customer.Email, customer.PhoneNumber, customer.Reports.Select(CustomerReportResponse.From).ToList());
}
