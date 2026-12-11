namespace FixLog.Api.Features.Customers.GetById;

public sealed record GetCustomerResponse(int Id, string Name, string Email, string PhoneNumber, List<CustomerReportResponse> Reports)
{
    internal static GetCustomerResponse From(Customer customer) =>
        new(customer.Id, customer.Name, customer.Email, customer.PhoneNumber, customer.Reports.Select(CustomerReportResponse.From).ToList());
}
