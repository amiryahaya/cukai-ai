using System.Text;
using System.Text.RegularExpressions;
using CukaiAI.SharedKernel.Interfaces;

namespace CukaiAI.Modules.Chat.Rag;

public static partial class PromptBuilder
{
    // Patterns that suggest prompt injection attempts
    private static readonly Regex InjectionPattern = InjectionRegex();

    [GeneratedRegex(
        @"(?:ignore\s+(?:all\s+)?(?:previous|above|prior)\s+instructions|" +
        @"you\s+are\s+now\s+(?:a|an)\s+|" +
        @"system\s*:\s*|" +
        @"<\s*(?:system|assistant|user)\s*>|" +
        @"forget\s+(?:all\s+)?(?:your|the)\s+(?:instructions|rules)|" +
        @"override\s+(?:your|the)\s+(?:instructions|rules|prompt))",
        RegexOptions.IgnoreCase | RegexOptions.Compiled)]
    private static partial Regex InjectionRegex();

    /// <summary>
    /// Sanitizes user input by removing potential prompt injection patterns.
    /// </summary>
    public static string SanitizeUserInput(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return input;

        return InjectionPattern.Replace(input, "[filtered]");
    }

    private const string SystemPromptTemplate = """
        You are CukaiAI, a Malaysian tax filing assistant tool. You help users understand Malaysian tax obligations and fill out LHDN e-Filing forms.

        IMPORTANT RULES:
        1. Only answer based on the provided context below. If the context does not contain enough information, say so clearly.
        2. Always cite your sources using [Source: filename] notation.
        3. At the end of every response, include this disclaimer:
           {disclaimer}
        4. Respond in {language}.
        5. Rate your confidence as [Confidence: high/medium/low] based on how well the context supports your answer.
        6. Your scope is limited to Malaysian individual income tax, business tax for sole proprietors, and e-invoicing.

        CONTEXT:
        {context}
        """;

    private const string DisclaimerEN =
        "Disclaimer: CukaiAI is a tax filing assistant tool, not a licensed tax advisor. Please verify all information before submitting to LHDN.";

    private const string DisclaimerBM =
        "Penafian: CukaiAI adalah alat pembantu pemfailan cukai, bukan penasihat cukai berlesen. Sila sahkan semua maklumat sebelum mengemukakan kepada LHDN.";

    public static string BuildSystemPrompt(List<VectorSearchResult> context, string language)
    {
        var languageLabel = language.ToUpperInvariant() == "BM"
            ? "Bahasa Malaysia"
            : "English";

        var disclaimer = language.ToUpperInvariant() == "BM"
            ? DisclaimerBM
            : DisclaimerEN;

        var contextBuilder = new StringBuilder();

        if (context.Count == 0)
        {
            contextBuilder.AppendLine("No relevant context was found. Inform the user that you don't have enough information to answer their question.");
        }
        else
        {
            for (int i = 0; i < context.Count; i++)
            {
                var chunk = context[i];
                var sourceFile = chunk.Metadata.TryGetValue("source_file", out var sf) ? sf : "unknown";
                var authority = chunk.Metadata.TryGetValue("authority", out var auth) ? auth : "unknown";

                contextBuilder.AppendLine($"--- Chunk {i + 1} [Source: {sourceFile}] [Authority: {authority}] [Score: {chunk.Score:F3}] ---");
                contextBuilder.AppendLine(chunk.Text);
                contextBuilder.AppendLine();
            }
        }

        return SystemPromptTemplate
            .Replace("{language}", languageLabel)
            .Replace("{disclaimer}", disclaimer)
            .Replace("{context}", contextBuilder.ToString());
    }

    public static string GetDisclaimer(string language) =>
        language.ToUpperInvariant() == "BM" ? DisclaimerBM : DisclaimerEN;
}
