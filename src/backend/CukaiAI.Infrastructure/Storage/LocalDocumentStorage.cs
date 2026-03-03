using CukaiAI.SharedKernel.Interfaces;
using Microsoft.Extensions.Configuration;

namespace CukaiAI.Infrastructure.Storage;

/// <summary>
/// Local filesystem implementation of IDocumentStorage for development.
/// Files are stored under a configurable base path (default: ./uploads/).
/// In production, swap for S3-compatible storage with KAZ encryption.
/// </summary>
public class LocalDocumentStorage : IDocumentStorage
{
    private readonly string _basePath;

    public LocalDocumentStorage(IConfiguration configuration)
    {
        _basePath = Path.GetFullPath(configuration["Storage:BasePath"] ?? "./uploads");
        Directory.CreateDirectory(_basePath);
    }

    public async Task<string> UploadAsync(Stream fileStream, string fileName, string contentType, CancellationToken ct = default)
    {
        // Sanitize filename — strip directory components
        var safeFileName = Path.GetFileName(fileName);
        var storagePath = $"{Guid.NewGuid():N}_{safeFileName}";
        var fullPath = Path.Combine(_basePath, storagePath);

        // Validate resolved path stays within base directory
        ValidatePathWithinBase(fullPath);

        var directory = Path.GetDirectoryName(fullPath);
        if (directory != null)
            Directory.CreateDirectory(directory);

        await using var fileOut = File.Create(fullPath);
        await fileStream.CopyToAsync(fileOut, ct);

        return storagePath;
    }

    public Task<Stream> DownloadAsync(string storagePath, CancellationToken ct = default)
    {
        var safeStoragePath = Path.GetFileName(storagePath);
        var fullPath = Path.Combine(_basePath, safeStoragePath);

        ValidatePathWithinBase(fullPath);

        if (!File.Exists(fullPath))
            throw new FileNotFoundException($"Document not found at storage path: {safeStoragePath}");

        Stream stream = File.OpenRead(fullPath);
        return Task.FromResult(stream);
    }

    public Task DeleteAsync(string storagePath, CancellationToken ct = default)
    {
        var safeStoragePath = Path.GetFileName(storagePath);
        var fullPath = Path.Combine(_basePath, safeStoragePath);

        ValidatePathWithinBase(fullPath);

        if (File.Exists(fullPath))
            File.Delete(fullPath);

        return Task.CompletedTask;
    }

    private void ValidatePathWithinBase(string fullPath)
    {
        var resolvedPath = Path.GetFullPath(fullPath);
        if (!resolvedPath.StartsWith(_basePath, StringComparison.Ordinal))
            throw new UnauthorizedAccessException("Path traversal attempt detected.");
    }
}
