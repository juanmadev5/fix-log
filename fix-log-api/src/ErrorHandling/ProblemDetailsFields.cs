using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;

namespace FixLog.Api.ErrorHandling;

/// <summary>Gives every error response the same fields, including the ones the framework writes by itself.</summary>
public static class ProblemDetailsFields
{
    public const string Code = "code";
    public const string FieldErrors = "fieldErrors";
    public const string FieldErrorCodes = "fieldErrorCodes";

    public static void Complete(ProblemDetailsContext context)
    {
        var problemDetails = context.ProblemDetails;
        problemDetails.Extensions.TryAdd(Code, ErrorCodes.FromStatus(problemDetails.Status));
        problemDetails.Detail ??= ReasonPhrases.GetReasonPhrase(problemDetails.Status ?? StatusCodes.Status500InternalServerError);
    }

    public static IActionResult MalformedRequest(ActionContext _) => new ObjectResult(new ProblemDetails
    {
        Status = StatusCodes.Status400BadRequest,
        Detail = "The request could not be read.",
        Extensions = { [Code] = ErrorCodes.MalformedRequest }
    })
    {
        StatusCode = StatusCodes.Status400BadRequest,
        ContentTypes = { "application/problem+json" }
    };
}
