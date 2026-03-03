using System.Diagnostics;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace CukaiAI.Host.Middleware;

/// <summary>
/// Logs all API requests with: timestamp, userId (from JWT), method, path, status code, and duration.
/// Masks sensitive fields (password, token, secret, key) in request/response bodies.
/// </summary>
public partial class AuditLogMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<AuditLogMiddleware> _logger;

    private const int MaxBodyCaptureBytes = 8192; // 8KB max body capture

    // Fields to mask in logged bodies
    private static readonly string[] SensitiveFields =
        ["password", "token", "refreshtoken", "accesstoken", "secret", "key", "authorization"];

    public AuditLogMiddleware(RequestDelegate next, ILogger<AuditLogMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "anonymous";
        var method = context.Request.Method;
        var path = context.Request.Path.ToString();

        // Capture request body for logging (masked)
        string? requestBody = null;
        if (IsJsonContentType(context.Request) && HasBody(context.Request))
        {
            context.Request.EnableBuffering();
            using var reader = new StreamReader(context.Request.Body, Encoding.UTF8, leaveOpen: true);
            var body = await reader.ReadToEndAsync();
            // Truncate large bodies
            requestBody = body.Length > MaxBodyCaptureBytes
                ? body[..MaxBodyCaptureBytes] + "...[truncated]"
                : body;
            context.Request.Body.Position = 0;
        }

        await _next(context);

        stopwatch.Stop();

        var maskedBody = requestBody != null ? MaskSensitiveFields(requestBody) : null;

        _logger.LogInformation(
            "Audit | {Timestamp:O} | User:{UserId} | {Method} {Path} | Status:{StatusCode} | Duration:{Duration}ms | Body:{Body}",
            DateTime.UtcNow,
            userId,
            method,
            path,
            context.Response.StatusCode,
            stopwatch.ElapsedMilliseconds,
            maskedBody ?? "none");
    }

    private static bool IsJsonContentType(HttpRequest request)
    {
        return request.ContentType?.Contains("application/json", StringComparison.OrdinalIgnoreCase) == true;
    }

    private static bool HasBody(HttpRequest request)
    {
        // Skip multipart/form-data (file uploads)
        if (request.ContentType?.Contains("multipart/form-data", StringComparison.OrdinalIgnoreCase) == true)
            return false;

        return request.Method is "POST" or "PUT" or "PATCH";
    }

    /// <summary>
    /// Masks sensitive fields in a JSON body string.
    /// </summary>
    public static string MaskSensitiveFields(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return json;

        try
        {
            var doc = JsonDocument.Parse(json);
            if (doc.RootElement.ValueKind != JsonValueKind.Object)
                return json;

            var masked = MaskObject(doc.RootElement);
            return JsonSerializer.Serialize(masked);
        }
        catch (JsonException)
        {
            return "[invalid-json]";
        }
    }

    private static Dictionary<string, object?> MaskObject(JsonElement element)
    {
        var result = new Dictionary<string, object?>();
        foreach (var property in element.EnumerateObject())
        {
            if (SensitiveFields.Contains(property.Name.ToLowerInvariant()))
            {
                result[property.Name] = "***MASKED***";
            }
            else if (property.Value.ValueKind == JsonValueKind.Object)
            {
                result[property.Name] = MaskObject(property.Value);
            }
            else if (property.Value.ValueKind == JsonValueKind.Array)
            {
                result[property.Name] = MaskArray(property.Value);
            }
            else
            {
                result[property.Name] = property.Value.ValueKind switch
                {
                    JsonValueKind.String => property.Value.GetString(),
                    JsonValueKind.Number => property.Value.TryGetInt64(out var l) ? l : property.Value.GetDouble(),
                    JsonValueKind.True => true,
                    JsonValueKind.False => false,
                    _ => null
                };
            }
        }
        return result;
    }

    private static List<object?> MaskArray(JsonElement element)
    {
        var result = new List<object?>();
        foreach (var item in element.EnumerateArray())
        {
            result.Add(item.ValueKind switch
            {
                JsonValueKind.Object => MaskObject(item),
                JsonValueKind.Array => MaskArray(item),
                JsonValueKind.String => item.GetString(),
                JsonValueKind.Number => item.TryGetInt64(out var l) ? l : (object?)item.GetDouble(),
                JsonValueKind.True => true,
                JsonValueKind.False => false,
                _ => null
            });
        }
        return result;
    }
}
