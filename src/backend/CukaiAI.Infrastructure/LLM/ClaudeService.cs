using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using CukaiAI.SharedKernel.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace CukaiAI.Infrastructure.LLM;

/// <summary>
/// Claude API implementation of ILlmService.
/// Calls the Anthropic Messages API (https://api.anthropic.com/v1/messages).
/// </summary>
public class ClaudeService : ILlmService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly string _model;
    private readonly ILogger<ClaudeService> _logger;

    private const string BaseUrl = "https://api.anthropic.com/v1/messages";
    private const string DefaultModel = "claude-sonnet-4-5-20250514";
    private const string ApiVersion = "2023-06-01";
    private const int MaxTokens = 4096;

    public ClaudeService(HttpClient httpClient, IConfiguration configuration, ILogger<ClaudeService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;

        _apiKey = configuration["Claude:ApiKey"]
            ?? throw new InvalidOperationException(
                "Claude:ApiKey is not configured. Set it in appsettings.json or environment variables.");

        _model = configuration["Claude:Model"] ?? DefaultModel;
    }

    private HttpRequestMessage CreateRequest(HttpMethod method, string url, HttpContent? content = null)
    {
        var request = new HttpRequestMessage(method, url) { Content = content };
        request.Headers.Add("x-api-key", _apiKey);
        request.Headers.Add("anthropic-version", ApiVersion);
        return request;
    }

    /// <inheritdoc/>
    public async Task<LlmResponse> GenerateAsync(LlmRequest request, CancellationToken ct = default)
    {
        var body = new ClaudeRequest
        {
            Model = _model,
            MaxTokens = MaxTokens,
            Temperature = request.Temperature,
            System = request.SystemPrompt,
            Messages =
            [
                new ClaudeMessage { Role = "user", Content = request.UserMessage }
            ]
        };

        var jsonContent = new StringContent(
            JsonSerializer.Serialize(body, JsonOptions),
            Encoding.UTF8,
            "application/json");

        var httpRequest = CreateRequest(HttpMethod.Post, BaseUrl, jsonContent);
        var response = await _httpClient.SendAsync(httpRequest, ct);

        if (!response.IsSuccessStatusCode)
        {
            var errorBody = await response.Content.ReadAsStringAsync(ct);
            _logger.LogError("Claude API error {StatusCode}: {Body}", response.StatusCode, errorBody);
            throw new HttpRequestException($"Claude API returned {response.StatusCode}: {errorBody}");
        }

        var result = await response.Content.ReadFromJsonAsync<ClaudeResponse>(JsonOptions, ct)
            ?? throw new InvalidOperationException("Failed to deserialize Claude API response.");

        var content = string.Join("", result.Content
            .Where(c => c.Type == "text")
            .Select(c => c.Text));

        return new LlmResponse(
            content,
            result.Usage.InputTokens,
            result.Usage.OutputTokens);
    }

    /// <inheritdoc/>
    public async IAsyncEnumerable<string> StreamAsync(
        LlmRequest request,
        [EnumeratorCancellation] CancellationToken ct = default)
    {
        var body = new ClaudeRequest
        {
            Model = _model,
            MaxTokens = MaxTokens,
            Temperature = request.Temperature,
            Stream = true,
            System = request.SystemPrompt,
            Messages =
            [
                new ClaudeMessage { Role = "user", Content = request.UserMessage }
            ]
        };

        var jsonContent = new StringContent(
            JsonSerializer.Serialize(body, JsonOptions),
            Encoding.UTF8,
            "application/json");

        var httpRequest = CreateRequest(HttpMethod.Post, BaseUrl, jsonContent);

        var response = await _httpClient.SendAsync(httpRequest, HttpCompletionOption.ResponseHeadersRead, ct);

        if (!response.IsSuccessStatusCode)
        {
            var errorBody = await response.Content.ReadAsStringAsync(ct);
            _logger.LogError("Claude API streaming error {StatusCode}: {Body}", response.StatusCode, errorBody);
            throw new HttpRequestException($"Claude API returned {response.StatusCode}: {errorBody}");
        }

        await using var stream = await response.Content.ReadAsStreamAsync(ct);
        using var reader = new StreamReader(stream);

        string? line;
        while ((line = await reader.ReadLineAsync(ct)) != null)
        {
            ct.ThrowIfCancellationRequested();

            if (string.IsNullOrEmpty(line))
                continue;

            if (!line.StartsWith("data: "))
                continue;

            var data = line[6..]; // Remove "data: " prefix

            if (data == "[DONE]")
                break;

            var text = TryParseSseText(data);
            if (text != null)
            {
                yield return text;
            }
        }
    }

    /// <summary>
    /// Tries to parse SSE event data and extract text content.
    /// Returns null if the event is not a content_block_delta or if parsing fails.
    /// </summary>
    private string? TryParseSseText(string data)
    {
        try
        {
            var sseEvent = JsonSerializer.Deserialize<ClaudeSseEvent>(data, JsonOptions);
            if (sseEvent?.Type == "content_block_delta" && sseEvent.Delta?.Text != null)
            {
                return sseEvent.Delta.Text;
            }
        }
        catch (JsonException)
        {
            _logger.LogDebug("Skipping malformed SSE event: {Data}", data);
        }

        return null;
    }

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    // --- Internal DTOs for Claude API ---

    private sealed class ClaudeRequest
    {
        public string Model { get; set; } = "";
        public int MaxTokens { get; set; }
        public float Temperature { get; set; }
        public bool? Stream { get; set; }
        public string System { get; set; } = "";
        public List<ClaudeMessage> Messages { get; set; } = [];
    }

    private sealed class ClaudeMessage
    {
        public string Role { get; set; } = "";
        public string Content { get; set; } = "";
    }

    private sealed class ClaudeResponse
    {
        public string Id { get; set; } = "";
        public string Type { get; set; } = "";
        public string Model { get; set; } = "";
        public List<ClaudeContentBlock> Content { get; set; } = [];
        public ClaudeUsage Usage { get; set; } = new();
    }

    private sealed class ClaudeContentBlock
    {
        public string Type { get; set; } = "";
        public string Text { get; set; } = "";
    }

    private sealed class ClaudeUsage
    {
        public int InputTokens { get; set; }
        public int OutputTokens { get; set; }
    }

    private sealed class ClaudeSseEvent
    {
        public string Type { get; set; } = "";
        public ClaudeSseDelta? Delta { get; set; }
    }

    private sealed class ClaudeSseDelta
    {
        public string? Type { get; set; }
        public string? Text { get; set; }
    }
}
