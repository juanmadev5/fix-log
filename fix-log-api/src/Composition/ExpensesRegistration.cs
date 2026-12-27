using FixLog.Api.Features.Expenses.Repositories;
using FixLog.Api.Features.Expenses.Services;

namespace FixLog.Api.Composition;

public static class ExpensesRegistration
{
    public static IServiceCollection AddExpenses(this IServiceCollection services)
    {
        services.AddScoped<IExpenseRepository, ExpenseRepository>();
        services.AddFeatureService<IExpenseService, ExpenseService>();

        return services;
    }
}
