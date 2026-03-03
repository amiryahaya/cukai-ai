using CukaiAI.SharedKernel.Entities;
using CukaiAI.SharedKernel.Interfaces;

namespace CukaiAI.Modules.Documents.DTOs;

public record DocumentDto(
    Guid Id,
    string FileName,
    string ContentType,
    long FileSizeBytes,
    string DocumentType,
    string Status,
    int AssessmentYear,
    DateTime CreatedAt);

public record ExtractionResultDto(
    ExtractedEAForm Data,
    List<ValidationWarning> Warnings);
