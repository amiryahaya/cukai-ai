using KBIndexer.Chunking;
using KBIndexer.Embedding;
using KBIndexer.Upload;
using Qdrant.Client;

namespace KBIndexer;

/// <summary>
/// KB Indexer — Processes markdown knowledge base files into Qdrant vector collections.
///
/// Usage:
///   KBIndexer --kb-path /path/to/knowledge-base [--qdrant-host localhost] [--qdrant-port 6334] [--dry-run] [--domain personal-tax]
/// </summary>
public class Program
{
    /// <summary>
    /// Directories within the KB that should be excluded from indexing.
    /// </summary>
    private static readonly HashSet<string> ExcludedDirs = new(StringComparer.OrdinalIgnoreCase)
    {
        "metadata",
        "source-pdfs",
        "sdk-samples",
        "postman",
        "signed",
        "payloads"
    };

    public static async Task<int> Main(string[] args)
    {
        // Parse arguments
        var options = ParseArgs(args);

        if (string.IsNullOrWhiteSpace(options.KbPath))
        {
            Console.Error.WriteLine("Error: --kb-path is required.");
            PrintUsage();
            return 1;
        }

        if (!Directory.Exists(options.KbPath))
        {
            Console.Error.WriteLine($"Error: Knowledge base directory not found: {options.KbPath}");
            return 1;
        }

        Console.WriteLine($"KB Indexer — Processing knowledge base at: {options.KbPath}");
        Console.WriteLine($"Mode: {(options.DryRun ? "DRY RUN (no upload)" : "LIVE")}");
        if (!string.IsNullOrWhiteSpace(options.DomainFilter))
            Console.WriteLine($"Domain filter: {options.DomainFilter}");
        Console.WriteLine();

        // Scan for markdown files
        var mdFiles = ScanMarkdownFiles(options.KbPath, options.DomainFilter);
        Console.WriteLine($"Found {mdFiles.Count} markdown files to process.");
        Console.WriteLine();

        if (mdFiles.Count == 0)
        {
            Console.WriteLine("No files to process. Exiting.");
            return 0;
        }

        // Initialize components
        var chunker = new MarkdownChunker();
        var metadataExtractor = new MetadataExtractor();
        IEmbeddingService embedder = new StubEmbedder();

        // Process all files
        var allChunks = new List<KBChunk>();
        var allEmbeddings = new List<float[]>();
        var allMetadata = new List<Dictionary<string, string>>();
        int totalFiles = 0;

        foreach (var filePath in mdFiles)
        {
            var relativePath = Path.GetRelativePath(options.KbPath, filePath).Replace('\\', '/');
            var content = await File.ReadAllTextAsync(filePath);

            // Chunk the file
            var chunks = chunker.Chunk(content, relativePath);
            if (chunks.Count == 0)
            {
                Console.WriteLine($"  SKIP {relativePath} (no content)");
                continue;
            }

            // Extract metadata for each chunk
            var fileMetadata = metadataExtractor.Extract(content, relativePath);

            // Try to merge with sources.json
            var domain = fileMetadata.GetValueOrDefault("domain", "unknown");
            var sourcesJsonPath = FindSourcesJson(options.KbPath, relativePath, domain);
            if (sourcesJsonPath != null && fileMetadata.TryGetValue("source_url", out var sourceUrl))
            {
                var additional = metadataExtractor.MergeWithSourcesJson(sourcesJsonPath, sourceUrl);
                foreach (var kvp in additional)
                {
                    fileMetadata.TryAdd(kvp.Key, kvp.Value);
                }
            }

            // Generate embeddings
            var texts = chunks.Select(c => c.Text).ToArray();
            var embeddings = await embedder.EmbedBatchAsync(texts);

            // Collect for upload
            for (int i = 0; i < chunks.Count; i++)
            {
                allChunks.Add(chunks[i]);
                allEmbeddings.Add(embeddings[i]);

                // Clone metadata and add chunk-specific topics
                var chunkMetadata = new Dictionary<string, string>(fileMetadata);
                allMetadata.Add(chunkMetadata);
            }

            totalFiles++;
            Console.WriteLine($"  OK   {relativePath} -> {chunks.Count} chunks (avg {texts.Average(t => t.Length):F0} chars)");
        }

        Console.WriteLine();
        Console.WriteLine($"Processed {totalFiles} files -> {allChunks.Count} total chunks");

        // Dry run: just report stats
        if (options.DryRun)
        {
            PrintDryRunStats(allChunks, allMetadata);
            return 0;
        }

        // Live run: upload to Qdrant
        Console.WriteLine();
        Console.WriteLine($"Connecting to Qdrant at {options.QdrantHost}:{options.QdrantPort}...");

        var qdrantClient = new QdrantClient(options.QdrantHost, options.QdrantPort);
        var uploader = new QdrantUploader(qdrantClient, embedder.Dimensions);

        await uploader.EnsureCollectionsExistAsync();
        await uploader.UploadChunksAsync(allChunks, allEmbeddings.ToArray(), allMetadata);

        Console.WriteLine();
        Console.WriteLine("Indexing complete.");
        return 0;
    }

    /// <summary>
    /// Scans the knowledge base directory for .md files, excluding metadata/ and source-pdfs/ directories.
    /// </summary>
    public static List<string> ScanMarkdownFiles(string kbPath, string? domainFilter = null)
    {
        var files = new List<string>();

        var searchDirs = new List<string>();
        if (!string.IsNullOrWhiteSpace(domainFilter))
        {
            var domainPath = Path.Combine(kbPath, domainFilter);
            if (Directory.Exists(domainPath))
                searchDirs.Add(domainPath);
            // Always include shared if filtering a domain
            if (domainFilter != "shared")
            {
                var sharedPath = Path.Combine(kbPath, "shared");
                if (Directory.Exists(sharedPath))
                    searchDirs.Add(sharedPath);
            }
        }
        else
        {
            searchDirs.Add(kbPath);
        }

        foreach (var dir in searchDirs)
        {
            var mdFiles = Directory.GetFiles(dir, "*.md", SearchOption.AllDirectories);
            foreach (var file in mdFiles)
            {
                // Check if any parent directory is in the excluded list
                if (IsExcluded(file, kbPath))
                    continue;
                files.Add(file);
            }
        }

        files.Sort(StringComparer.OrdinalIgnoreCase);
        return files;
    }

    /// <summary>
    /// Checks if a file should be excluded based on its directory path.
    /// </summary>
    private static bool IsExcluded(string filePath, string kbPath)
    {
        var relative = Path.GetRelativePath(kbPath, filePath).Replace('\\', '/');
        var parts = relative.Split('/');

        // Check each directory component
        foreach (var part in parts)
        {
            if (ExcludedDirs.Contains(part))
                return true;
        }

        return false;
    }

    /// <summary>
    /// Finds the sources.json file for a given domain.
    /// </summary>
    private static string? FindSourcesJson(string kbPath, string relativePath, string domain)
    {
        // Try domain-specific metadata
        var domainSourcesPath = Path.Combine(kbPath, domain, "metadata", "sources.json");
        if (File.Exists(domainSourcesPath))
            return domainSourcesPath;

        // Try shared metadata
        var sharedSourcesPath = Path.Combine(kbPath, "shared", "metadata", "sources.json");
        if (File.Exists(sharedSourcesPath))
            return sharedSourcesPath;

        return null;
    }

    /// <summary>
    /// Prints statistics in dry-run mode.
    /// </summary>
    private static void PrintDryRunStats(List<KBChunk> chunks, List<Dictionary<string, string>> metadataList)
    {
        Console.WriteLine();
        Console.WriteLine("=== DRY RUN STATS ===");
        Console.WriteLine($"Total chunks: {chunks.Count}");
        Console.WriteLine($"Total chars: {chunks.Sum(c => c.Text.Length):N0}");
        Console.WriteLine($"Avg chunk size: {chunks.Average(c => c.Text.Length):F0} chars");
        Console.WriteLine($"Max chunk size: {chunks.Max(c => c.Text.Length):N0} chars");
        Console.WriteLine($"Min chunk size: {chunks.Min(c => c.Text.Length):N0} chars");

        // Group by domain
        Console.WriteLine();
        Console.WriteLine("By domain:");
        var domainGroups = metadataList.GroupBy(m => m.GetValueOrDefault("domain", "unknown"));
        foreach (var group in domainGroups.OrderBy(g => g.Key))
        {
            var domainChunks = group.Count();
            var targetCollections = QdrantUploader.GetTargetCollections(group.Key);
            Console.WriteLine($"  {group.Key}: {domainChunks} chunks -> [{string.Join(", ", targetCollections)}]");
        }

        // Group by authority
        Console.WriteLine();
        Console.WriteLine("By authority:");
        var authGroups = metadataList.GroupBy(m => m.GetValueOrDefault("authority", "unknown"));
        foreach (var group in authGroups.OrderBy(g => g.Key))
        {
            Console.WriteLine($"  {group.Key}: {group.Count()} chunks");
        }
    }

    /// <summary>
    /// Parses command-line arguments.
    /// </summary>
    public static IndexerOptions ParseArgs(string[] args)
    {
        var options = new IndexerOptions();

        for (int i = 0; i < args.Length; i++)
        {
            switch (args[i])
            {
                case "--kb-path" when i + 1 < args.Length:
                    options.KbPath = args[++i];
                    break;
                case "--qdrant-host" when i + 1 < args.Length:
                    options.QdrantHost = args[++i];
                    break;
                case "--qdrant-port" when i + 1 < args.Length:
                    if (int.TryParse(args[++i], out var port))
                        options.QdrantPort = port;
                    break;
                case "--dry-run":
                    options.DryRun = true;
                    break;
                case "--domain" when i + 1 < args.Length:
                    options.DomainFilter = args[++i];
                    break;
                case "--help":
                case "-h":
                    PrintUsage();
                    break;
            }
        }

        return options;
    }

    private static void PrintUsage()
    {
        Console.WriteLine("Usage: KBIndexer --kb-path <path> [options]");
        Console.WriteLine();
        Console.WriteLine("Options:");
        Console.WriteLine("  --kb-path <path>      Path to knowledge-base/ directory (required)");
        Console.WriteLine("  --qdrant-host <host>   Qdrant host (default: localhost)");
        Console.WriteLine("  --qdrant-port <port>   Qdrant gRPC port (default: 6334)");
        Console.WriteLine("  --dry-run              Report chunk count and sizes without uploading");
        Console.WriteLine("  --domain <name>        Filter to specific domain (personal-tax, business-tax, e-invoicing, shared)");
        Console.WriteLine("  --help, -h             Show this help message");
    }
}

/// <summary>
/// Command-line options for the KB Indexer.
/// </summary>
public class IndexerOptions
{
    public string? KbPath { get; set; }
    public string QdrantHost { get; set; } = "localhost";
    public int QdrantPort { get; set; } = 6334;
    public bool DryRun { get; set; }
    public string? DomainFilter { get; set; }
}
