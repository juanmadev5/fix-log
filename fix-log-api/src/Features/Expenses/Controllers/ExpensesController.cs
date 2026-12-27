using FixLog.Api.Features.Expenses.Dtos;
using FixLog.Api.Features.Expenses.Services;
using FixLog.Api.Security;
using FixLog.Api.Shared.Pagination;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FixLog.Api.Features.Expenses.Controllers;

/// <summary>Operational expenses recorded by the authenticated user.</summary>
[ApiController]
[Authorize]
[Route("api/v1/expenses")]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status500InternalServerError)]
public sealed class ExpensesController(IExpenseService expenseService, ICurrentUser currentUser) : ControllerBase
{
    /// <summary>Lists the authenticated user's expenses, paginated.</summary>
    [HttpGet("")]
    [ProducesResponseType(typeof(PagedResponse<ExpenseResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> List([FromQuery] PageRequest pageRequest, CancellationToken ct) =>
        Ok(await expenseService.ListAsync(currentUser.Id, pageRequest, ct));

    /// <summary>Gets an expense of the authenticated user.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ExpenseResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken ct) =>
        Ok(await expenseService.GetAsync(id, currentUser.Id, ct));

    /// <summary>Creates an expense for the authenticated user.</summary>
    [HttpPost("")]
    [ProducesResponseType(typeof(ExpenseResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Create(CreateExpenseRequest request, CancellationToken ct)
    {
        var expense = await expenseService.CreateAsync(request, currentUser.Id, ct);
        return CreatedAtAction(nameof(GetById), new { id = expense.Id }, expense);
    }

    /// <summary>Replaces an expense of the authenticated user.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ExpenseResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(int id, UpdateExpenseRequest request, CancellationToken ct) =>
        Ok(await expenseService.UpdateAsync(id, request, currentUser.Id, ct));

    /// <summary>Deletes an expense of the authenticated user.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await expenseService.DeleteAsync(id, currentUser.Id, ct);
        return NoContent();
    }
}
