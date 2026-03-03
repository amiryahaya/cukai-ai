using CukaiAI.SharedKernel.Results;
using Microsoft.AspNetCore.Diagnostics;
using ProblemDetailsModel = Microsoft.AspNetCore.Mvc.ProblemDetails;

namespace CukaiAI.Host.ProblemDetails;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;
    private readonly IHostEnvironment _environment;

    public GlobalExceptionHandler(
        ILogger<GlobalExceptionHandler> logger,
        IHostEnvironment environment)
    {
        _logger = logger;
        _environment = environment;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        _logger.LogError(exception,
            "Unhandled exception on {Method} {Path}: {Message}",
            httpContext.Request.Method,
            httpContext.Request.Path,
            exception.Message);

        var error = MapExceptionToError(exception);
        var problemDetails = error.ToProblemDetails(httpContext);

        if (_environment.IsDevelopment())
        {
            problemDetails.Extensions["exception"] = exception.ToString();
        }

        httpContext.Response.StatusCode = problemDetails.Status ?? 500;
        httpContext.Response.ContentType = "application/problem+json";

        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true;
    }

    private static Error MapExceptionToError(Exception exception) => exception switch
    {
        ArgumentException ex => Error.Validation("validation.error", ex.Message),
        UnauthorizedAccessException ex => Error.Unauthorized("unauthorized", ex.Message),
        KeyNotFoundException ex => Error.NotFound("not_found", ex.Message),
        InvalidOperationException ex => Error.Validation("invalid_operation", ex.Message),
        NotSupportedException ex => Error.Validation("not_supported", ex.Message),
        _ => Error.Internal("internal_error", "An unexpected error occurred. Please try again later.")
    };
}
