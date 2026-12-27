using FixLog.Api.Persistence;

namespace FixLog.Api.Features.Customers.Domain;

public sealed class Customer : ITimestamped
{
    public const int MaxNameLength = 100;
    public const int MaxPhoneNumberLength = 20;

    public int Id { get; set; }

    public required int UserId { get; set; }

    public required string Name { get; set; }

    public required string Email { get; set; }

    public required string PhoneNumber { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}
