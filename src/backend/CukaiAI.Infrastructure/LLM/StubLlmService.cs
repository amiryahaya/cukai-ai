using System.Runtime.CompilerServices;
using CukaiAI.SharedKernel.Interfaces;

namespace CukaiAI.Infrastructure.LLM;

/// <summary>
/// Stub LLM service for development and testing.
/// Returns a canned response with proper citation, confidence, and disclaimer format.
/// </summary>
public class StubLlmService : ILlmService
{
    private const string CannedResponse = """
        Based on the provided context, here is the answer to your question:

        The EPF (Employees Provident Fund) contribution is eligible for tax relief under Section 49 of the Income Tax Act 1967. For YA 2025, the maximum relief for EPF contributions (including life insurance premiums for public sector employees) is RM4,000 under the mandatory EPF/approved schemes category. There is an additional RM3,000 available for voluntary EPF contributions or approved private retirement schemes (PRS).

        Key points:
        - Mandatory EPF contribution relief: up to RM4,000 [Source: reliefs-overview-ya2024-ya2025.md]
        - Voluntary EPF/PRS relief: up to RM3,000 [Source: nota-penerangan-be2024-part2-reliefs.md]
        - Total combined EPF-related relief: up to RM7,000
        - EPF contributions are reported in the EA form under item B3 [Source: borang-be-2024-field-reference.md]

        [Confidence: high]

        Disclaimer: CukaiAI is a tax filing assistant tool, not a licensed tax advisor. Please verify all information before submitting to LHDN.
        """;

    /// <inheritdoc/>
    public Task<LlmResponse> GenerateAsync(LlmRequest request, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        return Task.FromResult(new LlmResponse(CannedResponse, InputTokens: 1500, OutputTokens: 250));
    }

    /// <inheritdoc/>
    public async IAsyncEnumerable<string> StreamAsync(
        LlmRequest request,
        [EnumeratorCancellation] CancellationToken ct = default)
    {
        // Simulate streaming by yielding the response word by word
        var words = CannedResponse.Split(' ');
        foreach (var word in words)
        {
            ct.ThrowIfCancellationRequested();
            yield return word + " ";
            await Task.Delay(10, ct);
        }
    }
}
