using FixLog.Api.Features.Customers;
using FixLog.Api.Persistence;
using FixLog.Api.Shared.Errors;
using FixLog.Api.Shared.Http;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace FixLog.Api.Features.Reports.Edit;

public sealed class UpdateReport(AppDbContext db, IValidator<UpdateReportRequest> validator)
{
    public async Task<UpdateReportResponse> ExecuteAsync(int id, UpdateReportRequest dto, int userId, CancellationToken ct)
    {
        (await validator.ValidateAsync(dto, ct)).ThrowIfInvalid();
        await db.EnsureCustomerOwnedAsync(dto.CustomerId, userId, ct);
        var report = await db.Reports
            .FirstOrDefaultAsync(report => report.Id == id && report.UserId == userId, ct)
            ?? throw new NotFoundAppException("REPORT_NOT_FOUND", $"Report {id} was not found.");
        report.CustomerId = dto.CustomerId;
        report.Date = DateTime.SpecifyKind(dto.Date, DateTimeKind.Utc);
        report.Details = dto.Details;
        report.IsCompleted = dto.IsCompleted;
        report.IsPaid = dto.IsPaid;
        report.Cost = dto.Cost;
        await db.SaveChangesAsync(ct);
        return UpdateReportResponse.From(report);
    }
}
