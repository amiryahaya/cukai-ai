namespace CukaiAI.SharedKernel.Results;

public sealed record Error
{
    public string Code { get; }
    public string Message { get; }
    public ErrorType Type { get; }
    public Dictionary<string, string[]>? FieldErrors { get; init; }
    public Dictionary<string, object>? Extensions { get; init; }

    private Error(string code, string message, ErrorType type)
    {
        Code = code;
        Message = message;
        Type = type;
    }

    public static Error Validation(string code, string message, Dictionary<string, string[]>? fieldErrors = null) =>
        new(code, message, ErrorType.Validation) { FieldErrors = fieldErrors };

    public static Error Unauthorized(string code, string message) =>
        new(code, message, ErrorType.Unauthorized);

    public static Error Forbidden(string code, string message) =>
        new(code, message, ErrorType.Forbidden);

    public static Error NotFound(string code, string message) =>
        new(code, message, ErrorType.NotFound);

    public static Error Conflict(string code, string message) =>
        new(code, message, ErrorType.Conflict);

    public static Error RateLimited(string code, string message, Dictionary<string, object>? extensions = null) =>
        new(code, message, ErrorType.RateLimited) { Extensions = extensions };

    public static Error Internal(string code, string message) =>
        new(code, message, ErrorType.Internal);
}
