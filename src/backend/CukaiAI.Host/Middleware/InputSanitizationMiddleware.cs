using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace CukaiAI.Host.Middleware;

/// <summary>
/// Strips HTML tags from all string fields in request bodies to prevent XSS.
/// Preserves valid characters including Malaysian ringgit format "RM 2,500.00".
/// Applied to all POST/PUT/PATCH requests with JSON bodies.
/// </summary>
public partial class InputSanitizationMiddleware
{
    private readonly RequestDelegate _next;

    public InputSanitizationMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (IsJsonContentType(context.Request) && HasBody(context.Request))
        {
            context.Request.EnableBuffering();

            using var reader = new StreamReader(context.Request.Body, Encoding.UTF8, leaveOpen: true);
            var body = await reader.ReadToEndAsync();
            context.Request.Body.Position = 0;

            if (!string.IsNullOrWhiteSpace(body))
            {
                try
                {
                    var doc = JsonDocument.Parse(body);
                    var sanitized = SanitizeElement(doc.RootElement);
                    var sanitizedJson = JsonSerializer.Serialize(sanitized);

                    var sanitizedBytes = Encoding.UTF8.GetBytes(sanitizedJson);
                    context.Request.Body = new MemoryStream(sanitizedBytes);
                    context.Request.ContentLength = sanitizedBytes.Length;
                }
                catch (JsonException)
                {
                    // If body is not valid JSON, let it pass through to model binding for proper error handling
                }
            }
        }

        await _next(context);
    }

    private static bool IsJsonContentType(HttpRequest request)
    {
        return request.ContentType?.Contains("application/json", StringComparison.OrdinalIgnoreCase) == true;
    }

    private static bool HasBody(HttpRequest request)
    {
        return request.Method is "POST" or "PUT" or "PATCH";
    }

    private static object? SanitizeElement(JsonElement element)
    {
        return element.ValueKind switch
        {
            JsonValueKind.String => SanitizeString(element.GetString() ?? string.Empty),
            JsonValueKind.Object => SanitizeObject(element),
            JsonValueKind.Array => SanitizeArray(element),
            JsonValueKind.Number => element.TryGetInt64(out var l) ? l : element.GetDecimal(),
            JsonValueKind.True => true,
            JsonValueKind.False => false,
            _ => null
        };
    }

    private static Dictionary<string, object?> SanitizeObject(JsonElement element)
    {
        var result = new Dictionary<string, object?>();
        foreach (var property in element.EnumerateObject())
        {
            result[property.Name] = SanitizeElement(property.Value);
        }
        return result;
    }

    private static List<object?> SanitizeArray(JsonElement element)
    {
        var result = new List<object?>();
        foreach (var item in element.EnumerateArray())
        {
            result.Add(SanitizeElement(item));
        }
        return result;
    }

    /// <summary>
    /// Strips HTML tags from a string value while preserving valid content
    /// including "RM 2,500.00" format and special characters.
    /// </summary>
    public static string SanitizeString(string input)
    {
        if (string.IsNullOrEmpty(input))
            return input;

        // Strip HTML tags
        var sanitized = HtmlTagRegex().Replace(input, string.Empty);

        return sanitized;
    }

    [GeneratedRegex("<[^>]*>", RegexOptions.Compiled)]
    private static partial Regex HtmlTagRegex();
}
