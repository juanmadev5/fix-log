using System.Text.Json;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc.Filters;

namespace FixLog.Api.Validation;

/// <summary>Runs the registered validator of every action argument before the action.</summary>
public sealed class ValidationFilter(IServiceProvider serviceProvider) : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        foreach (var argument in context.ActionArguments.Values.OfType<object>())
        {
            await ValidateAsync(argument, context.HttpContext.RequestAborted);
        }

        await next();
    }

    private async Task ValidateAsync(object argument, CancellationToken ct)
    {
        var validatorType = typeof(IValidator<>).MakeGenericType(argument.GetType());
        if (serviceProvider.GetService(validatorType) is not IValidator validator) return;

        var validation = await validator.ValidateAsync(new ValidationContext<object>(argument), ct);
        if (validation.IsValid) return;

        throw new ValidationFailedException(FirstErrorOfEachField(validation));
    }

    private static List<FieldError> FirstErrorOfEachField(ValidationResult validation) =>
        validation.Errors
            .DistinctBy(failure => failure.PropertyName)
            .Select(failure => new FieldError(
                JsonNamingPolicy.CamelCase.ConvertName(failure.PropertyName),
                ValidationErrorCodes.FromRule(failure.ErrorCode),
                failure.ErrorMessage))
            .ToList();
}
