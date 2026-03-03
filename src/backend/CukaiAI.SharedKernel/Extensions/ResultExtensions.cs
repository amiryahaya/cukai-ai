using CukaiAI.SharedKernel.Results;
using Microsoft.AspNetCore.Http;
using ProblemDetailsModel = Microsoft.AspNetCore.Mvc.ProblemDetails;

namespace CukaiAI.SharedKernel.Extensions;

public static class ResultExtensions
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

    public static IResult ToProblemDetailsResult(this Error error, HttpContext? httpContext = null)
    {
        var (typeUri, title) = Mappings.GetValueOrDefault(error.Type, ("https://cukai.ai/errors/internal", "Internal Server Error"));
        var statusCode = (int)error.Type;

        var problemDetails = new ProblemDetailsModel
        {
            Type = typeUri,
            Title = title,
            Status = statusCode,
            Detail = error.Message,
            Instance = httpContext is not null
                ? $"{httpContext.Request.Method} {httpContext.Request.Path}"
                : null
        };

        if (httpContext is not null)
            problemDetails.Extensions["traceId"] = httpContext.TraceIdentifier;

        problemDetails.Extensions["errorCode"] = error.Code;

        if (error.FieldErrors is { Count: > 0 })
            problemDetails.Extensions["fieldErrors"] = error.FieldErrors;

        if (error.Extensions is { Count: > 0 })
        {
            foreach (var (key, value) in error.Extensions)
                problemDetails.Extensions[key] = value;
        }

        return Microsoft.AspNetCore.Http.Results.Json(problemDetails, statusCode: statusCode, contentType: "application/problem+json");
    }
}
