using FluentValidation;

namespace FixLog.Api.Features.Reports;

public interface IReportInput
{
    int CustomerId { get; }
    DateTime Date { get; }
    string Details { get; }
    bool IsCompleted { get; }
    bool IsPaid { get; }
    decimal Cost { get; }
}

public abstract class ReportInputValidator<T> : AbstractValidator<T> where T : IReportInput
{
    protected ReportInputValidator()
    {
        RuleFor(dto => dto.CustomerId).InclusiveBetween(1, int.MaxValue);
        RuleFor(dto => dto.Details).NotEmpty();
        RuleFor(dto => dto.Cost).InclusiveBetween(0m, decimal.MaxValue);
    }
}
