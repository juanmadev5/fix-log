namespace FixLog.Api.Features.Customers.Edit;

public sealed record UpdateCustomerResponse(int Id, string Name, string Email, string PhoneNumber, List<CustomerReportResponse> Reports)
{
    internal static UpdateCustomerResponse From(Customer customer) =>
        new(customer.Id, customer.Name, customer.Email, customer.PhoneNumber, customer.Reports.Select(CustomerReportResponse.From).ToList());
}
