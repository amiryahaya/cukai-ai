namespace KBIndexer.Chunking;

/// <summary>
/// Represents a single chunk of knowledge base content extracted from a markdown file.
/// </summary>
/// <param name="ChunkId">SHA256 hash of (source_file + section heading) for idempotent upsert.</param>
/// <param name="Text">The chunk content text.</param>
/// <param name="SourceFile">Relative path of the source markdown file within knowledge-base/.</param>
/// <param name="Section">The heading text that this chunk falls under.</param>
/// <param name="ParentSection">The parent heading (H1) if this chunk is under an H2/H3.</param>
public record KBChunk(
    string ChunkId,
    string Text,
    string SourceFile,
    string Section,
    string? ParentSection);
