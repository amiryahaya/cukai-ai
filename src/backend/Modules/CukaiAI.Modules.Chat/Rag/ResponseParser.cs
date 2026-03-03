using System.Text.RegularExpressions;
using CukaiAI.Modules.Chat.DTOs;

namespace CukaiAI.Modules.Chat.Rag;

public static partial class ResponseParser
{
    [GeneratedRegex(@"\[Source:\s*([^\]]+)\]", RegexOptions.IgnoreCase)]
    private static partial Regex CitationPattern();

    [GeneratedRegex(@"\[Confidence:\s*(high|medium|low)\]", RegexOptions.IgnoreCase)]
    private static partial Regex ConfidencePattern();

    private const string DisclaimerEN = "Disclaimer: CukaiAI is a tax filing assistant tool";
    private const string DisclaimerBM = "Penafian: CukaiAI adalah alat pembantu pemfailan cukai";

    public static ChatResponse Parse(string llmResponse, string language = "EN")
    {
        var citations = ExtractCitations(llmResponse);
        var confidence = ExtractConfidence(llmResponse);

        var disclaimer = PromptBuilder.GetDisclaimer(language);
        var hasDisclaimer = llmResponse.Contains(DisclaimerEN, StringComparison.OrdinalIgnoreCase)
                         || llmResponse.Contains(DisclaimerBM, StringComparison.OrdinalIgnoreCase);

        var answer = llmResponse;
        if (!hasDisclaimer)
        {
            answer = $"{llmResponse}\n\n{disclaimer}";
        }

        return new ChatResponse(answer, citations, confidence, disclaimer);
    }

    public static List<Citation> ExtractCitations(string text)
    {
        var matches = CitationPattern().Matches(text);
        var citations = new List<Citation>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (Match match in matches)
        {
            var sourceFile = match.Groups[1].Value.Trim();
            if (seen.Add(sourceFile))
            {
                citations.Add(new Citation(sourceFile, null));
            }
        }

        return citations;
    }

    public static string ExtractConfidence(string text)
    {
        var match = ConfidencePattern().Match(text);
        return match.Success ? match.Groups[1].Value.ToLowerInvariant() : "low";
    }
}
