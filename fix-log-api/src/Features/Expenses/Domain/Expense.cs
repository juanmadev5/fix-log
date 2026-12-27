using FixLog.Api.Persistence;

namespace FixLog.Api.Features.Expenses.Domain;

public sealed class Expense : ITimestamped
{
    public const int MaxTitleLength = 100;
    public const float MinPrice = 0.01f;
    public const int MinQuantity = 1;

    public int Id { get; set; }

    public required int UserId { get; set; }

    public required string Title { get; set; }

    public required string Details { get; set; }

    public required float Price { get; set; }

    public required int Quantity { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}
