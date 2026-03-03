namespace CukaiAI.SharedKernel.Interfaces;

/// <summary>
/// Request payload for LLM generation.
/// </summary>
/// <param name="SystemPrompt">The system prompt that sets the assistant's behavior and context.</param>
/// <param name="UserMessage">The user's question or message.</param>
/// <param name="Temperature">Sampling temperature (0.0–1.0). Lower = more deterministic.</param>
public record LlmRequest(string SystemPrompt, string UserMessage, float Temperature = 0.3f);

/// <summary>
/// Response from an LLM generation call.
/// </summary>
/// <param name="Content">The generated text content.</param>
/// <param name="InputTokens">Number of input tokens consumed.</param>
/// <param name="OutputTokens">Number of output tokens generated.</param>
public record LlmResponse(string Content, int InputTokens, int OutputTokens);

/// <summary>
/// Interface for Large Language Model interactions.
/// </summary>
public interface ILlmService
{
    /// <summary>
    /// Generates a complete response from the LLM.
    /// </summary>
    Task<LlmResponse> GenerateAsync(LlmRequest request, CancellationToken ct = default);

    /// <summary>
    /// Streams response tokens from the LLM as they are generated.
    /// </summary>
    IAsyncEnumerable<string> StreamAsync(LlmRequest request, CancellationToken ct = default);
}
