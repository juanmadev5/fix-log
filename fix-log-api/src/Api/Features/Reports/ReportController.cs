using FixLog.Api.Features.Reports.Create;
using FixLog.Api.Features.Reports.Delete;
using FixLog.Api.Features.Reports.Edit;
using FixLog.Api.Features.Reports.GetAll;
using FixLog.Api.Features.Reports.GetById;
using FixLog.Api.Shared.Http;
using FixLog.Api.Shared.Pagination;
using Microsoft.AspNetCore.Mvc;

namespace FixLog.Api.Features.Reports;

/// <summary>Work reports recorded by the authenticated user for their customers.</summary>
[Route("api/v1/report")]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ApiController]
public class ReportController(
    CreateReport createReportOperation,
    DeleteReport deleteReportOperation,
    UpdateReport updateReportOperation,
    ListReports listReportsOperation,
    GetReport getReportOperation) : ApiControllerBase
{

    /// <summary>Lists the authenticated user's reports, paginated.</summary>
    [HttpGet("")]
    [ProducesResponseType(typeof(PagedResult<ListReportsResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] int page = PaginationDefaults.DefaultPage, [FromQuery(Name = PaginationDefaults.PageSizeQueryName)] int pageSize = PaginationDefaults.DefaultPageSize, CancellationToken ct = default)
    {
        var result = await listReportsOperation.ExecuteAsync(GetUserId(), page, pageSize, ct);
        return Ok(result);
    }

    /// <summary>Gets a single report owned by the authenticated user.</summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(GetReportResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var result = await getReportOperation.ExecuteAsync(id, GetUserId(), ct);
        return Ok(result);
    }

    /// <summary>Creates a report for the authenticated user.</summary>
    [HttpPost("")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(CreateReportResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Create(CreateReportRequest dto, CancellationToken ct)
    {
        var result = await createReportOperation.ExecuteAsync(dto, GetUserId(), ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>Replaces a report owned by the authenticated user.</summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(UpdateReportResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Edit(int id, UpdateReportRequest dto, CancellationToken ct)
    {
        var result = await updateReportOperation.ExecuteAsync(id, dto, GetUserId(), ct);
        return Ok(result);
    }

    /// <summary>Deletes a report owned by the authenticated user.</summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await deleteReportOperation.ExecuteAsync(id, GetUserId(), ct);
        return NoContent();
    }
}
