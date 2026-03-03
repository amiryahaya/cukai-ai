using System.Text.Json;
using CukaiAI.Modules.Documents.DTOs;
using CukaiAI.SharedKernel.Entities;
using CukaiAI.SharedKernel.Enums;
using CukaiAI.SharedKernel.Interfaces;
using CukaiAI.SharedKernel.Results;
using CukaiAI.SharedKernel.Validation;

namespace CukaiAI.Modules.Documents.Services;

public class DocumentService
{
    private readonly IDocumentStorage _storage;
    private readonly IDocumentRepository _repository;
    private readonly IDocumentExtractor _extractor;
    private readonly IEAFormValidator _validator;

    private const long MaxFileSizeBytes = 10 * 1024 * 1024; // 10MB

    private static readonly HashSet<string> AllowedContentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/jpeg",
        "image/png",
        "application/pdf"
    };

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false
    };

    public DocumentService(
        IDocumentStorage storage,
        IDocumentRepository repository,
        IDocumentExtractor extractor,
        IEAFormValidator validator)
    {
        _storage = storage;
        _repository = repository;
        _extractor = extractor;
        _validator = validator;
    }

    public async Task<Result<Document>> UploadAsync(
        Guid userId,
        Stream file,
        string fileName,
        string contentType,
        int assessmentYear,
        DocumentType docType,
        CancellationToken ct = default)
    {
        if (file.Length > MaxFileSizeBytes)
            return DomainErrors.Document.FileTooLarge((int)(MaxFileSizeBytes / (1024 * 1024)));

        if (!AllowedContentTypes.Contains(contentType))
            return DomainErrors.Document.UnsupportedContentType(contentType);

        if (!FileSignatureValidator.IsValidSignature(file, contentType))
            return DomainErrors.Document.ContentMismatch();

        var storagePath = await _storage.UploadAsync(file, fileName, contentType, ct);

        var document = new Document
        {
            UserId = userId,
            OriginalFileName = fileName,
            StoragePath = storagePath,
            ContentType = contentType,
            FileSizeBytes = file.Length,
            DocumentType = docType,
            Status = DocumentStatus.Uploaded,
            AssessmentYear = assessmentYear
        };

        return await _repository.CreateAsync(document, ct);
    }

    public async Task<Result<Document>> GetByIdAsync(Guid userId, Guid documentId, CancellationToken ct = default)
    {
        var document = await _repository.GetByIdAsync(documentId, ct);
        if (document is null || document.UserId != userId)
            return DomainErrors.Document.NotFound(documentId);
        return document;
    }

    public async Task<Result<List<Document>>> GetAllAsync(Guid userId, CancellationToken ct = default)
    {
        return await _repository.GetByUserIdAsync(userId, ct);
    }

    public async Task<Result<ExtractionResultDto>> ExtractAsync(Guid userId, Guid documentId, CancellationToken ct = default)
    {
        var document = await _repository.GetByIdAsync(documentId, ct);
        if (document is null)
            return DomainErrors.Document.NotFound(documentId);

        if (document.UserId != userId)
            return DomainErrors.Document.NotOwned();

        document.Status = DocumentStatus.Processing;
        await _repository.UpdateAsync(document, ct);

        try
        {
            using var documentStream = await _storage.DownloadAsync(document.StoragePath, ct);

            var extracted = await _extractor.ExtractEAFormAsync(documentStream, document.ContentType, ct);

            var warnings = _validator.Validate(extracted);

            var result = new ExtractionResultDto(extracted, warnings);

            document.ExtractionResultJson = JsonSerializer.Serialize(result, JsonOptions);
            document.Status = DocumentStatus.Extracted;
            await _repository.UpdateAsync(document, ct);

            return result;
        }
        catch (Exception)
        {
            document.Status = DocumentStatus.Failed;
            await _repository.UpdateAsync(document, ct);
            throw;
        }
    }

    public async Task<Result<ExtractionResultDto>> GetExtractionAsync(Guid userId, Guid documentId, CancellationToken ct = default)
    {
        var document = await _repository.GetByIdAsync(documentId, ct);
        if (document is null || document.UserId != userId)
            return DomainErrors.Document.NotFound(documentId);

        if (string.IsNullOrEmpty(document.ExtractionResultJson))
            return DomainErrors.Document.ExtractionNotFound();

        var result = JsonSerializer.Deserialize<ExtractionResultDto>(document.ExtractionResultJson, JsonOptions);
        if (result is null)
            return DomainErrors.Document.DeserializationFailed();

        return result;
    }
}
