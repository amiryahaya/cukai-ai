using CukaiAI.SharedKernel.Results;
using ProblemDetailsModel = Microsoft.AspNetCore.Mvc.ProblemDetails;

namespace CukaiAI.Host.ProblemDetails;

public static class ErrorTypeMappings
{
    private static readonly Dictionary<ErrorType, (string Type, string Title)> Mappings = new()
    {
        [ErrorType.Validation] = ("https://cukai.ai/errors/validation", "Validation Error"),
        [ErrorType.Unauthorized] = ("https://cukai.ai/errors/unauthorized", "Unauthorized"),
        [ErrorType.Forbidden] = ("https://cukai.ai/errors/forbidden", "Forbidden"),
        [ErrorType.NotFound] = ("https://cukai.ai/errors/not-found", "Not Found"),
        [ErrorType.Conflict] = ("https://cukai.ai/errors/conflict", "Conflict"),
        [ErrorType.RateLimited] = ("https://cukai.ai/errors/rate-limited", "Rate Limited"),
        [ErrorType.Internal] = ("https://cukai.ai/errors/internal", "Internal Server Error")
    };

    public static ProblemDetailsModel ToProblemDetails(this Error error, HttpContext httpContext)
    {
        var (typeUri, title) = Mappings.GetValueOrDefault(error.Type, ("https://cukai.ai/errors/internal", "Internal Server Error"));
        var statusCode = (int)error.Type;

        var problemDetails = new ProblemDetailsModel
        {
            Type = typeUri,
            Title = title,
            Status = statusCode,
            Detail = error.Message,
            Instance = $"{httpContext.Request.Method} {httpContext.Request.Path}"
        };

        problemDetails.Extensions["traceId"] = httpContext.TraceIdentifier;
        problemDetails.Extensions["errorCode"] = error.Code;

        if (error.FieldErrors is { Count: > 0 })
        {
            problemDetails.Extensions["fieldErrors"] = error.FieldErrors;
        }

        if (error.Extensions is { Count: > 0 })
        {
            foreach (var (key, value) in error.Extensions)
            {
                problemDetails.Extensions[key] = value;
            }
        }

        return problemDetails;
    }

    public static IResult ToProblemDetailsResult(this Error error, HttpContext httpContext)
    {
        var problemDetails = error.ToProblemDetails(httpContext);
        return Results.Json(problemDetails, statusCode: problemDetails.Status ?? 500, contentType: "application/problem+json");
    }
}
