using FixLog.Api.Features.Reports;
namespace FixLog.Api.Features.Customers;

public class Customer
{

    public int Id { get; set; }

    public required int UserId { get; set; }

    public required string Name { get; set; }

    public required string Email { get; set; }

    public required string PhoneNumber { get; set; }

    public List<Report> Reports { get; set; } = [];

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}
