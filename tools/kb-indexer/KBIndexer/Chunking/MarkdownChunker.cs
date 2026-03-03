using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace KBIndexer.Chunking;

/// <summary>
/// Splits markdown files into chunks at H2/H3 heading boundaries.
/// Each chunk carries the H1 title as context prefix.
/// Tables within a section stay together. Large sections are split at paragraph boundaries.
/// </summary>
public class MarkdownChunker
{
    /// <summary>
    /// Maximum character count per chunk before splitting at paragraph boundaries.
    /// Approximation: 1 token ~ 4 chars, 1500 tokens ~ 6000 chars.
    /// </summary>
    private const int MaxChunkChars = 6000;

    /// <summary>
    /// Regex to match H1, H2, or H3 headings at the start of a line.
    /// </summary>
    private static readonly Regex HeadingRegex = new(@"^(#{1,3})\s+(.+)$", RegexOptions.Multiline);

    /// <summary>
    /// Chunks a markdown file into KBChunk records.
    /// </summary>
    /// <param name="content">Full markdown content of the file.</param>
    /// <param name="sourceFile">Relative path of the file within knowledge-base/.</param>
    /// <returns>List of chunks extracted from the file.</returns>
    public List<KBChunk> Chunk(string content, string sourceFile)
    {
        if (string.IsNullOrWhiteSpace(content))
            return [];

        var lines = content.Split('\n');
        var chunks = new List<KBChunk>();

        // Extract H1 title (first # heading)
        string? h1Title = null;
        string? headerBlock = ExtractHeaderBlock(lines);

        // Parse all headings with their positions
        var sections = ParseSections(lines, out h1Title);

        if (sections.Count == 0)
        {
            // No headings at all: treat entire file as one chunk
            var chunkId = ComputeChunkId(sourceFile, "(no-heading)");
            chunks.Add(new KBChunk(chunkId, content.Trim(), sourceFile, "(no-heading)", null));
            return chunks;
        }

        if (sections.Count == 1 && sections[0].Level == 1)
        {
            // Only H1 heading, no H2/H3: treat as single chunk
            var chunkId = ComputeChunkId(sourceFile, sections[0].Heading);
            chunks.Add(new KBChunk(chunkId, content.Trim(), sourceFile, sections[0].Heading, null));
            return chunks;
        }

        // Build chunks from sections
        string? currentParent = h1Title;

        for (int i = 0; i < sections.Count; i++)
        {
            var section = sections[i];

            if (section.Level == 1)
            {
                currentParent = section.Heading;
                // H1 content before first H2 becomes a chunk only if there's significant content
                // (not just the header block / blockquote metadata)
                int nextSectionLine = i + 1 < sections.Count ? sections[i + 1].StartLine : lines.Length;
                var h1Content = ExtractSectionContent(lines, section.StartLine, nextSectionLine);
                if (HasSignificantContent(h1Content))
                {
                    var prefixed = h1Content.Trim();
                    var chunkId = ComputeChunkId(sourceFile, section.Heading);
                    chunks.Add(new KBChunk(chunkId, prefixed, sourceFile, section.Heading, null));
                }
                continue;
            }

            // For H2/H3 sections
            if (section.Level == 2)
            {
                currentParent = h1Title;
            }

            int endLine = i + 1 < sections.Count ? sections[i + 1].StartLine : lines.Length;
            var sectionContent = ExtractSectionContent(lines, section.StartLine, endLine);

            if (string.IsNullOrWhiteSpace(sectionContent))
                continue;

            // Prefix with H1 context
            var text = h1Title != null && section.Level >= 2
                ? $"# {h1Title}\n\n{sectionContent.Trim()}"
                : sectionContent.Trim();

            // Include header block in the first content chunk
            if (chunks.Count == 0 && headerBlock != null)
            {
                text = $"{headerBlock}\n\n{text}";
            }

            // Check if section exceeds max size
            if (text.Length > MaxChunkChars)
            {
                var subChunks = SplitAtParagraphBoundaries(text, sourceFile, section.Heading, currentParent);
                chunks.AddRange(subChunks);
            }
            else
            {
                var chunkId = ComputeChunkId(sourceFile, section.Heading);
                chunks.Add(new KBChunk(chunkId, text, sourceFile, section.Heading, currentParent));
            }
        }

        // If no chunks were generated (edge case), create one from entire content
        if (chunks.Count == 0)
        {
            var chunkId = ComputeChunkId(sourceFile, h1Title ?? "(no-heading)");
            chunks.Add(new KBChunk(chunkId, content.Trim(), sourceFile, h1Title ?? "(no-heading)", null));
        }

        // Ensure header block is in the first chunk if not already included
        if (headerBlock != null && chunks.Count > 0 && !chunks[0].Text.Contains("> Source:"))
        {
            var first = chunks[0];
            chunks[0] = first with { Text = $"{headerBlock}\n\n{first.Text}" };
        }

        return chunks;
    }

    /// <summary>
    /// Extracts the > Source: / > Authority: / > Last fetched: header block from the top of the file.
    /// </summary>
    private static string? ExtractHeaderBlock(string[] lines)
    {
        var headerLines = new List<string>();
        bool inHeader = false;

        foreach (var line in lines)
        {
            var trimmed = line.TrimStart();
            if (trimmed.StartsWith("> "))
            {
                inHeader = true;
                headerLines.Add(line);
            }
            else if (inHeader && string.IsNullOrWhiteSpace(trimmed))
            {
                break;
            }
            else if (inHeader)
            {
                break;
            }
            else if (trimmed.StartsWith("# "))
            {
                // H1 before header block
                continue;
            }
            else if (!string.IsNullOrWhiteSpace(trimmed))
            {
                break;
            }
        }

        return headerLines.Count > 0 ? string.Join("\n", headerLines) : null;
    }

    /// <summary>
    /// Parses all heading sections from the markdown lines.
    /// </summary>
    private static List<SectionInfo> ParseSections(string[] lines, out string? h1Title)
    {
        h1Title = null;
        var sections = new List<SectionInfo>();

        for (int i = 0; i < lines.Length; i++)
        {
            var match = HeadingRegex.Match(lines[i]);
            if (match.Success)
            {
                int level = match.Groups[1].Value.Length;
                string heading = match.Groups[2].Value.Trim();

                if (level == 1 && h1Title == null)
                    h1Title = heading;

                sections.Add(new SectionInfo(level, heading, i));
            }
        }

        return sections;
    }

    /// <summary>
    /// Extracts content between two line indices.
    /// </summary>
    private static string ExtractSectionContent(string[] lines, int startLine, int endLine)
    {
        var sb = new StringBuilder();
        for (int i = startLine; i < endLine && i < lines.Length; i++)
        {
            sb.AppendLine(lines[i]);
        }
        return sb.ToString();
    }

    /// <summary>
    /// Checks whether a section has significant content beyond just the heading,
    /// blockquote metadata (> Source:, > Authority:, etc.), and whitespace.
    /// </summary>
    private static bool HasSignificantContent(string sectionContent)
    {
        var lines = sectionContent.Split('\n');
        foreach (var line in lines)
        {
            var trimmed = line.Trim();
            if (string.IsNullOrWhiteSpace(trimmed))
                continue;
            if (trimmed.StartsWith("# "))
                continue; // H1 heading itself
            if (trimmed.StartsWith("> "))
                continue; // Blockquote metadata
            // Found a line that is actual content
            return true;
        }
        return false;
    }

    /// <summary>
    /// Splits a large section at paragraph boundaries (double newlines).
    /// </summary>
    private List<KBChunk> SplitAtParagraphBoundaries(string text, string sourceFile, string section, string? parentSection)
    {
        var chunks = new List<KBChunk>();
        var paragraphs = Regex.Split(text, @"\n\n+");
        var currentChunk = new StringBuilder();
        int partIndex = 0;

        foreach (var paragraph in paragraphs)
        {
            if (string.IsNullOrWhiteSpace(paragraph))
                continue;

            // Check if the paragraph contains a table — don't split mid-table
            if (currentChunk.Length + paragraph.Length + 2 > MaxChunkChars && currentChunk.Length > 0)
            {
                // Emit current chunk
                var chunkSection = partIndex == 0 ? section : $"{section} (part {partIndex + 1})";
                var chunkId = ComputeChunkId(sourceFile, chunkSection);
                chunks.Add(new KBChunk(chunkId, currentChunk.ToString().Trim(), sourceFile, chunkSection, parentSection));
                currentChunk.Clear();
                partIndex++;
            }

            if (currentChunk.Length > 0)
                currentChunk.Append("\n\n");
            currentChunk.Append(paragraph);
        }

        // Emit remaining content
        if (currentChunk.Length > 0)
        {
            var chunkSection = partIndex == 0 ? section : $"{section} (part {partIndex + 1})";
            var chunkId = ComputeChunkId(sourceFile, chunkSection);
            chunks.Add(new KBChunk(chunkId, currentChunk.ToString().Trim(), sourceFile, chunkSection, parentSection));
        }

        return chunks;
    }

    /// <summary>
    /// Computes a deterministic chunk ID from source file and section heading using SHA256.
    /// </summary>
    public static string ComputeChunkId(string sourceFile, string section)
    {
        var input = $"{sourceFile}::{section}";
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexStringLower(hash);
    }

    /// <summary>
    /// Converts a SHA256 hex string to a deterministic UUID (v5-like).
    /// Uses first 16 bytes of the hash to form a UUID.
    /// </summary>
    public static Guid ChunkIdToGuid(string chunkIdHex)
    {
        var bytes = Convert.FromHexString(chunkIdHex);
        // Take first 16 bytes for UUID
        var guidBytes = new byte[16];
        Array.Copy(bytes, guidBytes, 16);
        // Set version to 5 (name-based SHA) and variant to RFC 4122
        guidBytes[6] = (byte)((guidBytes[6] & 0x0F) | 0x50); // version 5
        guidBytes[8] = (byte)((guidBytes[8] & 0x3F) | 0x80); // variant RFC 4122
        return new Guid(guidBytes);
    }

    private record SectionInfo(int Level, string Heading, int StartLine);
}
