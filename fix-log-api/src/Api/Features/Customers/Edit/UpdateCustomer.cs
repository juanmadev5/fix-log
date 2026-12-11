using FixLog.Api.Persistence;
using FixLog.Api.Shared.Errors;
using FixLog.Api.Shared.Http;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace FixLog.Api.Features.Customers.Edit;

public sealed class UpdateCustomer(AppDbContext db, IValidator<UpdateCustomerRequest> validator)
{
    public async Task<UpdateCustomerResponse> ExecuteAsync(int id, UpdateCustomerRequest dto, int userId, CancellationToken ct)
    {
        (await validator.ValidateAsync(dto, ct)).ThrowIfInvalid();
        var customer = await db.Customers.Include(customer => customer.Reports)
            .FirstOrDefaultAsync(customer => customer.Id == id && customer.UserId == userId, ct)
            ?? throw new NotFoundAppException("CUSTOMER_NOT_FOUND", $"Customer {id} was not found.");
        customer.Name = dto.Name;
        customer.Email = dto.Email;
        customer.PhoneNumber = dto.PhoneNumber;
        await db.SaveChangesAsync(ct);
        return UpdateCustomerResponse.From(customer);
    }
}
