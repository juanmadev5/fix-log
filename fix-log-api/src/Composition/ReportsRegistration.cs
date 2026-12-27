using FixLog.Api.Features.Reports.Repositories;
using FixLog.Api.Features.Reports.Services;

namespace FixLog.Api.Composition;

public static class ReportsRegistration
{
    public static IServiceCollection AddReports(this IServiceCollection services)
    {
        services.AddScoped<IReportRepository, ReportRepository>();
        services.AddFeatureService<IReportService, ReportService>();

        return services;
    }
}
