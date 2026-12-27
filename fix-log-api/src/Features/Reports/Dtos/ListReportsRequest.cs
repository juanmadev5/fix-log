using Microsoft.AspNetCore.Mvc;

namespace FixLog.Api.Features.Reports.Dtos;

public sealed record ListReportsRequest
{
    /// <summary>Returns only the reports of this customer.</summary>
    [FromQuery(Name = "customerId")]
    public int? CustomerId { get; init; }
}
