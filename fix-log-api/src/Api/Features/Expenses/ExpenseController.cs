using FixLog.Api.Features.Expenses.Create;
using FixLog.Api.Features.Expenses.Delete;
using FixLog.Api.Features.Expenses.Edit;
using FixLog.Api.Features.Expenses.GetAll;
using FixLog.Api.Features.Expenses.GetById;
using FixLog.Api.Shared.Http;
using FixLog.Api.Shared.Pagination;
using Microsoft.AspNetCore.Mvc;

namespace FixLog.Api.Features.Expenses;

/// <summary>Operational expenses recorded by the authenticated user.</summary>
[Route("api/v1/expense")]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ApiController]
public class ExpenseController(
    CreateExpense createExpenseOperation,
    DeleteExpense deleteExpenseOperation,
    UpdateExpense updateExpenseOperation,
    ListExpenses listExpensesOperation,
    GetExpense getExpenseOperation) : ApiControllerBase
{

    /// <summary>Lists the authenticated user's expenses, paginated.</summary>
    [HttpGet("")]
    [ProducesResponseType(typeof(PagedResult<ListExpensesResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] int page = PaginationDefaults.DefaultPage, [FromQuery(Name = PaginationDefaults.PageSizeQueryName)] int pageSize = PaginationDefaults.DefaultPageSize, CancellationToken ct = default)
    {
        var result = await listExpensesOperation.ExecuteAsync(GetUserId(), page, pageSize, ct);
        return Ok(result);
    }

    /// <summary>Gets a single expense owned by the authenticated user.</summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(GetExpenseResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var result = await getExpenseOperation.ExecuteAsync(id, GetUserId(), ct);
        return Ok(result);
    }

    /// <summary>Creates an expense for the authenticated user.</summary>
    [HttpPost("")]
    [ProducesResponseType(typeof(CreateExpenseResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Create(CreateExpenseRequest dto, CancellationToken ct)
    {
        var result = await createExpenseOperation.ExecuteAsync(dto, GetUserId(), ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>Replaces an expense owned by the authenticated user.</summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(UpdateExpenseResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Edit(int id, UpdateExpenseRequest dto, CancellationToken ct)
    {
        var result = await updateExpenseOperation.ExecuteAsync(id, dto, GetUserId(), ct);
        return Ok(result);
    }

    /// <summary>Deletes an expense owned by the authenticated user.</summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await deleteExpenseOperation.ExecuteAsync(id, GetUserId(), ct);
        return NoContent();
    }
}
