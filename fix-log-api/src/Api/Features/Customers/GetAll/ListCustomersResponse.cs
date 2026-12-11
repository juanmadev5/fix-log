namespace FixLog.Api.Features.Customers.GetAll;

public sealed record ListCustomersResponse(int Id, string Name, string Email, string PhoneNumber, List<CustomerReportResponse> Reports)
{
    internal static ListCustomersResponse From(Customer customer) =>
        new(customer.Id, customer.Name, customer.Email, customer.PhoneNumber, customer.Reports.Select(CustomerReportResponse.From).ToList());
}
