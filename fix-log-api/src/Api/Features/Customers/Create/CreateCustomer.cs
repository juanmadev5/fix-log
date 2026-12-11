using FixLog.Api.Persistence;
using FixLog.Api.Shared.Http;
using FluentValidation;

namespace FixLog.Api.Features.Customers.Create;

public sealed class CreateCustomer(AppDbContext db, IValidator<CreateCustomerRequest> validator, ILogger<CreateCustomer> logger)
{
    public async Task<CreateCustomerResponse> ExecuteAsync(CreateCustomerRequest dto, int userId, CancellationToken ct)
    {
        (await validator.ValidateAsync(dto, ct)).ThrowIfInvalid();
        var customer = new Customer
        {
            UserId = userId,
            Name = dto.Name,
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber
        };
        db.Customers.Add(customer);
        await db.SaveChangesAsync(ct);
        logger.LogInformation("Customer {CustomerId} created for user {UserId}", customer.Id, userId);
        return CreateCustomerResponse.From(customer);
    }
}
