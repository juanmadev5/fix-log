using FixLog.Api.Features.Customers.Dtos;
using FixLog.Api.Features.Customers.Services;
using FixLog.Api.Security;
using FixLog.Api.Shared.Pagination;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FixLog.Api.Features.Customers.Controllers;

/// <summary>Customers owned by the authenticated user.</summary>
[ApiController]
[Authorize]
[Route("api/v1/customers")]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status500InternalServerError)]
public sealed class CustomersController(ICustomerService customerService, ICurrentUser currentUser) : ControllerBase
{
    /// <summary>Lists the authenticated user's customers, paginated.</summary>
    [HttpGet("")]
    [ProducesResponseType(typeof(PagedResponse<CustomerResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> List([FromQuery] PageRequest pageRequest, CancellationToken ct) =>
        Ok(await customerService.ListAsync(currentUser.Id, pageRequest, ct));

    /// <summary>Gets a customer of the authenticated user.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(CustomerResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken ct) =>
        Ok(await customerService.GetAsync(id, currentUser.Id, ct));

    /// <summary>Creates a customer for the authenticated user.</summary>
    [HttpPost("")]
    [ProducesResponseType(typeof(CustomerResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Create(CreateCustomerRequest request, CancellationToken ct)
    {
        var customer = await customerService.CreateAsync(request, currentUser.Id, ct);
        return CreatedAtAction(nameof(GetById), new { id = customer.Id }, customer);
    }

    /// <summary>Replaces a customer of the authenticated user.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(CustomerResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(int id, UpdateCustomerRequest request, CancellationToken ct) =>
        Ok(await customerService.UpdateAsync(id, request, currentUser.Id, ct));

    /// <summary>Deletes a customer of the authenticated user and its reports.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await customerService.DeleteAsync(id, currentUser.Id, ct);
        return NoContent();
    }
}
