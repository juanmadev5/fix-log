using FixLog.Api.Features.Customers.Create;
using FixLog.Api.Features.Customers.Delete;
using FixLog.Api.Features.Customers.Edit;
using FixLog.Api.Features.Customers.GetAll;
using FixLog.Api.Features.Customers.GetById;
using FixLog.Api.Shared.Http;
using FixLog.Api.Shared.Pagination;
using Microsoft.AspNetCore.Mvc;

namespace FixLog.Api.Features.Customers;

/// <summary>Customers owned by the authenticated user, with their associated reports.</summary>
[Route("api/v1/customer")]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ApiController]
public class CustomerController(
    CreateCustomer createCustomerOperation,
    DeleteCustomer deleteCustomerOperation,
    UpdateCustomer updateCustomerOperation,
    ListCustomers listCustomersOperation,
    GetCustomer getCustomerOperation) : ApiControllerBase
{

    /// <summary>Lists the authenticated user's customers, paginated.</summary>
    [HttpGet("")]
    [ProducesResponseType(typeof(PagedResult<ListCustomersResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] int page = PaginationDefaults.DefaultPage, [FromQuery(Name = PaginationDefaults.PageSizeQueryName)] int pageSize = PaginationDefaults.DefaultPageSize, CancellationToken ct = default)
    {
        var result = await listCustomersOperation.ExecuteAsync(GetUserId(), page, pageSize, ct);
        return Ok(result);
    }

    /// <summary>Gets a single customer owned by the authenticated user.</summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(GetCustomerResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var result = await getCustomerOperation.ExecuteAsync(id, GetUserId(), ct);
        return Ok(result);
    }

    /// <summary>Creates a customer for the authenticated user.</summary>
    [HttpPost("")]
    [ProducesResponseType(typeof(CreateCustomerResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Create(CreateCustomerRequest dto, CancellationToken ct)
    {
        var result = await createCustomerOperation.ExecuteAsync(dto, GetUserId(), ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>Replaces a customer owned by the authenticated user.</summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(UpdateCustomerResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Edit(int id, UpdateCustomerRequest dto, CancellationToken ct)
    {
        var result = await updateCustomerOperation.ExecuteAsync(id, dto, GetUserId(), ct);
        return Ok(result);
    }

    /// <summary>Deletes a customer owned by the authenticated user.</summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await deleteCustomerOperation.ExecuteAsync(id, GetUserId(), ct);
        return NoContent();
    }
}
