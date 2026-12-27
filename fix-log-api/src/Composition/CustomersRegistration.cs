using FixLog.Api.Features.Customers.Repositories;
using FixLog.Api.Features.Customers.Services;

namespace FixLog.Api.Composition;

public static class CustomersRegistration
{
    public static IServiceCollection AddCustomers(this IServiceCollection services)
    {
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddFeatureService<ICustomerService, CustomerService>();

        return services;
    }
}
