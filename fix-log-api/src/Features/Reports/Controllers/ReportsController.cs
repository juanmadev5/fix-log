using FixLog.Api.Features.Reports.Dtos;
using FixLog.Api.Features.Reports.Services;
using FixLog.Api.Security;
using FixLog.Api.Shared.Pagination;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FixLog.Api.Features.Reports.Controllers;

/// <summary>Work reports recorded by the authenticated user for their customers.</summary>
[ApiController]
[Authorize]
[Route("api/v1/reports")]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status500InternalServerError)]
public sealed class ReportsController(IReportService reportService, ICurrentUser currentUser) : ControllerBase
{
    /// <summary>Lists the authenticated user's reports, paginated and optionally of a single customer.</summary>
    [HttpGet("")]
    [ProducesResponseType(typeof(PagedResponse<ReportResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> List([FromQuery] ListReportsRequest filter, [FromQuery] PageRequest pageRequest, CancellationToken ct) =>
        Ok(await reportService.ListAsync(currentUser.Id, filter, pageRequest, ct));

    /// <summary>Gets a report of the authenticated user.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ReportResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken ct) =>
        Ok(await reportService.GetAsync(id, currentUser.Id, ct));

    /// <summary>Creates a report for the authenticated user's customer.</summary>
    [HttpPost("")]
    [ProducesResponseType(typeof(ReportResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Create(CreateReportRequest request, CancellationToken ct)
    {
        var report = await reportService.CreateAsync(request, currentUser.Id, ct);
        return CreatedAtAction(nameof(GetById), new { id = report.Id }, report);
    }

    /// <summary>Replaces a report of the authenticated user.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ReportResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(int id, UpdateReportRequest request, CancellationToken ct) =>
        Ok(await reportService.UpdateAsync(id, request, currentUser.Id, ct));

    /// <summary>Deletes a report of the authenticated user.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await reportService.DeleteAsync(id, currentUser.Id, ct);
        return NoContent();
    }
}
