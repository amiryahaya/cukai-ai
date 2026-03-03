using System.Text.Json;
using System.Text.RegularExpressions;

namespace KBIndexer.Chunking;

/// <summary>
/// Extracts metadata from markdown header blocks and file paths.
/// KB files start with blockquote headers like:
///   > Source: https://...
///   > Authority: Primary (LHDN official)
///   > Last fetched: 2026-03-02
/// </summary>
public class MetadataExtractor
{
    private static readonly Regex SourceRegex = new(@"^>\s*Source:\s*(.+)$", RegexOptions.Multiline);
    private static readonly Regex AuthorityRegex = new(@"^>\s*Authority:\s*(.+)$", RegexOptions.Multiline);
    private static readonly Regex LastFetchedRegex = new(@"^>\s*Last fetched:\s*(.+)$", RegexOptions.Multiline);
    private static readonly Regex H2Regex = new(@"^##\s+(.+)$", RegexOptions.Multiline);

    /// <summary>
    /// Extracts all metadata from a markdown file's content and path.
    /// </summary>
    /// <param name="content">Full markdown content.</param>
    /// <param name="relativePath">Relative path within knowledge-base/ (e.g., "personal-tax/reliefs/reliefs-detailed-ya2025.md").</param>
    /// <returns>Dictionary of metadata key-value pairs.</returns>
    public Dictionary<string, string> Extract(string content, string relativePath)
    {
        var metadata = new Dictionary<string, string>();

        // Extract source URL
        var sourceMatch = SourceRegex.Match(content);
        if (sourceMatch.Success)
            metadata["source_url"] = sourceMatch.Groups[1].Value.Trim();

        // Extract authority
        var authorityMatch = AuthorityRegex.Match(content);
        if (authorityMatch.Success)
        {
            var authorityRaw = authorityMatch.Groups[1].Value.Trim();
            metadata["authority"] = NormalizeAuthority(authorityRaw);
        }

        // Extract last verified date
        var lastFetchedMatch = LastFetchedRegex.Match(content);
        if (lastFetchedMatch.Success)
            metadata["last_verified"] = lastFetchedMatch.Groups[1].Value.Trim();

        // Detect domain from path
        metadata["domain"] = DetectDomain(relativePath);

        // Extract section from path (folder after domain)
        metadata["section"] = DetectSection(relativePath);

        // Detect language
        metadata["language"] = DetectLanguage(relativePath, content);

        // Extract topics from H2 headings
        var topics = ExtractTopics(content);
        if (topics.Count > 0)
            metadata["topics"] = string.Join(", ", topics);

        return metadata;
    }

    /// <summary>
    /// Normalizes the authority string to one of: "Primary", "Third-party", or "Synthesized".
    /// </summary>
    private static string NormalizeAuthority(string raw)
    {
        var lower = raw.ToLowerInvariant();
        if (lower.Contains("primary"))
            return "Primary";
        if (lower.Contains("third") || lower.Contains("third-party"))
            return "Third-party";
        if (lower.Contains("synthesized") || lower.Contains("synthesised"))
            return "Synthesized";
        // Default: extract first word
        return raw.Split(' ', '(')[0].Trim();
    }

    /// <summary>
    /// Detects the domain from the file path.
    /// </summary>
    public static string DetectDomain(string relativePath)
    {
        var normalized = relativePath.Replace('\\', '/');
        if (normalized.Contains("personal-tax"))
            return "personal-tax";
        if (normalized.Contains("business-tax"))
            return "business-tax";
        if (normalized.Contains("e-invoicing"))
            return "e-invoicing";
        if (normalized.Contains("shared"))
            return "shared";
        return "unknown";
    }

    /// <summary>
    /// Extracts the section from the relative path (folder after domain).
    /// E.g., "personal-tax/reliefs/file.md" -> "reliefs"
    /// </summary>
    public static string DetectSection(string relativePath)
    {
        var normalized = relativePath.Replace('\\', '/');
        var parts = normalized.Split('/', StringSplitOptions.RemoveEmptyEntries);

        // Find the domain part index
        for (int i = 0; i < parts.Length; i++)
        {
            if (parts[i] is "personal-tax" or "business-tax" or "e-invoicing" or "shared")
            {
                // The next part (if it exists and is not the filename) is the section
                if (i + 1 < parts.Length - 1)
                    return parts[i + 1];
                if (i + 1 < parts.Length && !parts[i + 1].EndsWith(".md"))
                    return parts[i + 1];
                return "root";
            }
        }

        return "unknown";
    }

    /// <summary>
    /// Detects the language of the content. Default is "EN".
    /// Returns "BM" if file name contains "-bm" or content contains Bahasa header.
    /// </summary>
    public static string DetectLanguage(string relativePath, string content)
    {
        var fileName = Path.GetFileNameWithoutExtension(relativePath).ToLowerInvariant();
        if (fileName.Contains("-bm") || fileName.Contains("_bm"))
            return "BM";

        // Check for Bahasa Malaysia indicators in content
        if (content.Contains("Bahasa Malaysia", StringComparison.OrdinalIgnoreCase) ||
            content.Contains("Bahasa Melayu", StringComparison.OrdinalIgnoreCase))
            return "BM";

        return "EN";
    }

    /// <summary>
    /// Extracts topic names from H2 headings in the content.
    /// </summary>
    public static List<string> ExtractTopics(string content)
    {
        var topics = new List<string>();
        var matches = H2Regex.Matches(content);
        foreach (Match match in matches)
        {
            var topic = match.Groups[1].Value.Trim();
            // Clean up markdown formatting
            topic = topic.Replace("**", "").Replace("*", "").Trim();
            if (!string.IsNullOrWhiteSpace(topic))
                topics.Add(topic);
        }
        return topics;
    }

    /// <summary>
    /// Merges additional metadata from a sources.json file by looking up the source URL.
    /// </summary>
    /// <param name="sourcesJsonPath">Path to the sources.json file.</param>
    /// <param name="sourceUrl">The source URL to look up.</param>
    /// <returns>Dictionary of additional metadata from sources.json, or empty if not found.</returns>
    public Dictionary<string, string> MergeWithSourcesJson(string sourcesJsonPath, string sourceUrl)
    {
        var additional = new Dictionary<string, string>();

        if (!File.Exists(sourcesJsonPath) || string.IsNullOrWhiteSpace(sourceUrl))
            return additional;

        try
        {
            var json = File.ReadAllText(sourcesJsonPath);
            using var doc = JsonDocument.Parse(json);

            if (!doc.RootElement.TryGetProperty("sources", out var sourcesArray))
                return additional;

            foreach (var source in sourcesArray.EnumerateArray())
            {
                if (source.TryGetProperty("url", out var urlProp) &&
                    urlProp.GetString()?.Equals(sourceUrl, StringComparison.OrdinalIgnoreCase) == true)
                {
                    if (source.TryGetProperty("id", out var idProp))
                        additional["source_id"] = idProp.GetString() ?? "";

                    if (source.TryGetProperty("title", out var titleProp))
                        additional["source_title"] = titleProp.GetString() ?? "";

                    if (source.TryGetProperty("type", out var typeProp))
                        additional["source_type"] = typeProp.GetString() ?? "";

                    if (source.TryGetProperty("status", out var statusProp))
                        additional["source_status"] = statusProp.GetString() ?? "";

                    break;
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Warning: Failed to read sources.json at {sourcesJsonPath}: {ex.Message}");
        }

        return additional;
    }
}
