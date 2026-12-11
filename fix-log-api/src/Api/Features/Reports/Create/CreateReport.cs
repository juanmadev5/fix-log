using FixLog.Api.Features.Customers;
using FixLog.Api.Persistence;
using FixLog.Api.Shared.Http;
using FluentValidation;

namespace FixLog.Api.Features.Reports.Create;

public sealed class CreateReport(AppDbContext db, IValidator<CreateReportRequest> validator, ILogger<CreateReport> logger)
{
    public async Task<CreateReportResponse> ExecuteAsync(CreateReportRequest dto, int userId, CancellationToken ct)
    {
        (await validator.ValidateAsync(dto, ct)).ThrowIfInvalid();
        await db.EnsureCustomerOwnedAsync(dto.CustomerId, userId, ct);
        var report = new Report
        {
            UserId = userId,
            CustomerId = dto.CustomerId,
            Date = DateTime.SpecifyKind(dto.Date, DateTimeKind.Utc),
            Details = dto.Details,
            IsCompleted = dto.IsCompleted,
            IsPaid = dto.IsPaid,
            Cost = dto.Cost
        };
        db.Reports.Add(report);
        await db.SaveChangesAsync(ct);
        logger.LogInformation("Report {ReportId} created for user {UserId}", report.Id, userId);
        return CreateReportResponse.From(report);
    }
}
