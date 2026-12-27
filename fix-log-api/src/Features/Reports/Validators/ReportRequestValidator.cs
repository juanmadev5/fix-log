using FixLog.Api.Features.Reports.Dtos;
using FluentValidation;

namespace FixLog.Api.Features.Reports.Validators;

public abstract class ReportRequestValidator<TRequest> : AbstractValidator<TRequest>
    where TRequest : ReportRequest
{
    protected ReportRequestValidator()
    {
        RuleFor(request => request.CustomerId).InclusiveBetween(1, int.MaxValue);
        RuleFor(request => request.Details).NotEmpty();
        RuleFor(request => request.Cost).InclusiveBetween(0m, decimal.MaxValue);
    }
}
