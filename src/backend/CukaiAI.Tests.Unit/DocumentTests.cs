using CukaiAI.Modules.Identity.Services;
using CukaiAI.Modules.Documents.Services;
using CukaiAI.Modules.PersonalTax.Services;
using CukaiAI.SharedKernel.Entities;
using CukaiAI.SharedKernel.Enums;
using CukaiAI.SharedKernel.Interfaces;
using CukaiAI.Infrastructure.Extraction;
using NSubstitute;

namespace CukaiAI.Tests.Unit;

public class DocumentTests
{
    // Valid magic byte headers for file signature validation
    private static readonly byte[] JpegHeader = [0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x10];
    private static readonly byte[] PngHeader = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A];
    private static readonly byte[] PdfHeader = [0x25, 0x50, 0x44, 0x46, 0x2D, 0x31];

    private static Stream CreateStreamWithHeader(byte[] header, int totalSize = 1024)
    {
        var bytes = new byte[totalSize];
        Array.Copy(header, bytes, header.Length);
        return new MemoryStream(bytes);
    }

    private readonly EAFormValidator _validator = new();

    // 1. EAValidator_RequiredFields_GrossSalary — Null GrossSalary returns warning
    [Fact]
    public void EAValidator_RequiredFields_GrossSalary()
    {
        var form = new ExtractedEAForm
        {
            GrossSalary = null,
            AssessmentYear = 2024,
            EmployeeTin = "IG 10234567080"
        };

        var warnings = _validator.Validate(form);

        Assert.Contains(warnings, w => w.Field == "GrossSalary");
    }

    // 2. EAValidator_EPFDeviation_Warning — EPF at 5% of gross warns
    [Fact]
    public void EAValidator_EPFDeviation_Warning()
    {
        var form = new ExtractedEAForm
        {
            GrossSalary = 100000m,
            EpfEmployee = 5000m, // 5% — should warn (deviation > 2%)
            AssessmentYear = 2024,
            EmployeeTin = "IG 10234567080"
        };

        var warnings = _validator.Validate(form);

        Assert.Contains(warnings, w => w.Field == "EpfEmployee");
    }

    // 3. EAValidator_EPFNormal_NoWarning — EPF at 11% of gross no warning
    [Fact]
    public void EAValidator_EPFNormal_NoWarning()
    {
        var form = new ExtractedEAForm
        {
            GrossSalary = 84000m,
            EpfEmployee = 9240m, // 11% exactly
            AssessmentYear = 2024,
            EmployeeTin = "IG 10234567080"
        };

        var warnings = _validator.Validate(form);

        Assert.DoesNotContain(warnings, w => w.Field == "EpfEmployee");
    }

    // 4. EAValidator_SOCSOCap_Warning — SOCSO > RM4,200 warns
    [Fact]
    public void EAValidator_SOCSOCap_Warning()
    {
        var form = new ExtractedEAForm
        {
            GrossSalary = 84000m,
            EpfEmployee = 9240m,
            SocsoEmployee = 5000m, // Exceeds RM4,200 annual cap
            AssessmentYear = 2024,
            EmployeeTin = "IG 10234567080"
        };

        var warnings = _validator.Validate(form);

        Assert.Contains(warnings, w => w.Field == "SocsoEmployee");
    }

    // 5. EAValidator_GrossMatchesComponents — Validates component sum
    // PCB should not exceed gross salary
    [Fact]
    public void EAValidator_GrossMatchesComponents()
    {
        var form = new ExtractedEAForm
        {
            GrossSalary = 50000m,
            EpfEmployee = 5500m,
            PcbAmount = 60000m, // PCB > gross — should warn
            AssessmentYear = 2024,
            EmployeeTin = "IG 10234567080"
        };

        var warnings = _validator.Validate(form);

        Assert.Contains(warnings, w => w.Field == "PcbAmount");
    }

    // 6. EAValidator_NegativeAmount_Warning — Negative amounts warn
    [Fact]
    public void EAValidator_NegativeAmount_Warning()
    {
        var form = new ExtractedEAForm
        {
            GrossSalary = 84000m,
            EpfEmployee = -1000m, // Negative — should warn
            AssessmentYear = 2024,
            EmployeeTin = "IG 10234567080"
        };

        var warnings = _validator.Validate(form);

        Assert.Contains(warnings, w => w.Field == "EpfEmployee" && w.Severity == "High");
    }

    // 7. EAValidator_MissingTIN_Warning — Null TIN warns
    [Fact]
    public void EAValidator_MissingTIN_Warning()
    {
        var form = new ExtractedEAForm
        {
            GrossSalary = 84000m,
            EpfEmployee = 9240m,
            AssessmentYear = 2024,
            EmployeeTin = null // Missing TIN
        };

        var warnings = _validator.Validate(form);

        Assert.Contains(warnings, w => w.Field == "EmployeeTin");
    }

    // 8. Upload_RejectOversize — File > 10MB rejected
    [Fact]
    public async Task Upload_RejectOversize()
    {
        var storage = Substitute.For<IDocumentStorage>();
        var repo = Substitute.For<IDocumentRepository>();
        var extractor = Substitute.For<IDocumentExtractor>();
        var validator = Substitute.For<IEAFormValidator>();
        var service = new DocumentService(storage, repo, extractor, validator);

        // Create a stream that reports > 10MB
        using var largeStream = new MemoryStream(new byte[11 * 1024 * 1024]);

        var result = await service.UploadAsync(Guid.NewGuid(), largeStream, "large.pdf", "application/pdf", 2024, DocumentType.EAForm);

        Assert.True(result.IsFailure);
        Assert.Equal("document.file_too_large", result.Error.Code);
    }

    // 9. Upload_RejectUnsupportedFormat — .doc rejected
    [Fact]
    public async Task Upload_RejectUnsupportedFormat()
    {
        var storage = Substitute.For<IDocumentStorage>();
        var repo = Substitute.For<IDocumentRepository>();
        var extractor = Substitute.For<IDocumentExtractor>();
        var validator = Substitute.For<IEAFormValidator>();
        var service = new DocumentService(storage, repo, extractor, validator);

        using var stream = new MemoryStream(new byte[1024]);

        var result = await service.UploadAsync(Guid.NewGuid(), stream, "test.doc", "application/msword", 2024, DocumentType.EAForm);

        Assert.True(result.IsFailure);
        Assert.Equal("document.unsupported_type", result.Error.Code);
    }

    // 10. Upload_AcceptJpgPngPdf — jpg, png, pdf accepted (with valid magic bytes)
    [Theory]
    [InlineData("test.jpg", "image/jpeg")]
    [InlineData("test.png", "image/png")]
    [InlineData("test.pdf", "application/pdf")]
    public async Task Upload_AcceptJpgPngPdf(string fileName, string contentType)
    {
        var storage = Substitute.For<IDocumentStorage>();
        storage.UploadAsync(Arg.Any<Stream>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns("storage/path");

        var repo = Substitute.For<IDocumentRepository>();
        repo.CreateAsync(Arg.Any<Document>(), Arg.Any<CancellationToken>())
            .Returns(callInfo =>
            {
                var doc = callInfo.ArgAt<Document>(0);
                doc.Id = Guid.NewGuid();
                return doc;
            });

        var extractor = Substitute.For<IDocumentExtractor>();
        var validator = Substitute.For<IEAFormValidator>();
        var service = new DocumentService(storage, repo, extractor, validator);

        // Use valid magic byte headers for file signature validation
        var header = contentType switch
        {
            "image/jpeg" => JpegHeader,
            "image/png" => PngHeader,
            "application/pdf" => PdfHeader,
            _ => Array.Empty<byte>()
        };
        using var stream = CreateStreamWithHeader(header);

        var result = await service.UploadAsync(
            Guid.NewGuid(), stream, fileName, contentType, 2024, DocumentType.EAForm);

        Assert.True(result.IsSuccess);
        Assert.Equal(fileName, result.Value.OriginalFileName);
        Assert.Equal(contentType, result.Value.ContentType);
        Assert.Equal(DocumentStatus.Uploaded, result.Value.Status);
    }

    // 10b. Upload_RejectMismatchedContentType — wrong magic bytes rejected
    [Fact]
    public async Task Upload_RejectMismatchedContentType()
    {
        var storage = Substitute.For<IDocumentStorage>();
        var repo = Substitute.For<IDocumentRepository>();
        var extractor = Substitute.For<IDocumentExtractor>();
        var validator = Substitute.For<IEAFormValidator>();
        var service = new DocumentService(storage, repo, extractor, validator);

        // PNG header but declared as JPEG
        using var stream = CreateStreamWithHeader(PngHeader);

        var result = await service.UploadAsync(
            Guid.NewGuid(), stream, "test.jpg", "image/jpeg", 2024, DocumentType.EAForm);

        Assert.True(result.IsFailure);
        Assert.Equal("document.content_mismatch", result.Error.Code);
    }

    // 11. VisionExtractor_ParseStructuredResponse — Stub returns valid ExtractedEAForm
    [Fact]
    public async Task VisionExtractor_ParseStructuredResponse()
    {
        var extractor = new StubDocumentExtractor();

        using var stream = new MemoryStream(new byte[100]);
        var result = await extractor.ExtractEAFormAsync(stream, "image/jpeg");

        Assert.NotNull(result);
        Assert.Equal("Syarikat Contoh Sdn Bhd", result.EmployerName);
        Assert.Equal(84000.00m, result.GrossSalary);
        Assert.Equal(9240.00m, result.EpfEmployee);
        Assert.Equal(2024, result.AssessmentYear);
        Assert.NotEmpty(result.FieldConfidence);
    }

    // ======================================================================
    // Batch 1 — Ownership tests (1.10)
    // ======================================================================

    // 13. ExtractAsync enforces ownership
    [Fact]
    public async Task ExtractAsync_EnforcesOwnership()
    {
        var storage = Substitute.For<IDocumentStorage>();
        var repo = Substitute.For<IDocumentRepository>();
        var extractor = Substitute.For<IDocumentExtractor>();
        var validator = Substitute.For<IEAFormValidator>();
        var service = new DocumentService(storage, repo, extractor, validator);

        var ownerId = Guid.NewGuid();
        var attackerId = Guid.NewGuid();
        var docId = Guid.NewGuid();

        repo.GetByIdAsync(docId, Arg.Any<CancellationToken>()).Returns(new Document
        {
            Id = docId,
            UserId = ownerId,
            Status = DocumentStatus.Uploaded,
            StoragePath = "test/path.pdf",
            ContentType = "application/pdf"
        });

        // Attacker trying to extract another user's document
        var result = await service.ExtractAsync(attackerId, docId);
        Assert.True(result.IsFailure);
        Assert.Equal("document.not_owned", result.Error.Code);
    }

    // 14. ExtractAsync allows owner
    [Fact]
    public async Task ExtractAsync_AllowsOwner()
    {
        var storage = Substitute.For<IDocumentStorage>();
        storage.DownloadAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(new MemoryStream(new byte[100]));

        var repo = Substitute.For<IDocumentRepository>();
        var extractor = Substitute.For<IDocumentExtractor>();
        extractor.ExtractEAFormAsync(Arg.Any<Stream>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(new ExtractedEAForm { GrossSalary = 50000m, AssessmentYear = 2024 });

        var validator = Substitute.For<IEAFormValidator>();
        validator.Validate(Arg.Any<ExtractedEAForm>()).Returns(new List<ValidationWarning>());

        var service = new DocumentService(storage, repo, extractor, validator);

        var ownerId = Guid.NewGuid();
        var docId = Guid.NewGuid();

        repo.GetByIdAsync(docId, Arg.Any<CancellationToken>()).Returns(new Document
        {
            Id = docId,
            UserId = ownerId,
            Status = DocumentStatus.Uploaded,
            StoragePath = "test/path.pdf",
            ContentType = "application/pdf"
        });
        repo.UpdateAsync(Arg.Any<Document>(), Arg.Any<CancellationToken>()).Returns(Task.CompletedTask);

        // Owner should succeed
        var result = await service.ExtractAsync(ownerId, docId);
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
    }

    // 12. VisionExtractor_HandleLowConfidence — Low confidence fields flagged
    [Fact]
    public async Task VisionExtractor_HandleLowConfidence()
    {
        var extractor = new StubDocumentExtractor();

        using var stream = new MemoryStream(new byte[100]);
        var result = await extractor.ExtractEAFormAsync(stream, "image/jpeg");

        // All stub fields should have confidence scores
        Assert.True(result.FieldConfidence.Count > 0);

        // Check that confidence values are in valid range
        foreach (var (field, confidence) in result.FieldConfidence)
        {
            Assert.InRange(confidence, 0.0, 1.0);
        }

        // taxExemptAllowances has the lowest confidence (0.85) in the stub
        Assert.True(result.FieldConfidence["taxExemptAllowances"] < 0.90);
        // grossSalary has high confidence (0.98) in the stub
        Assert.True(result.FieldConfidence["grossSalary"] >= 0.95);
    }
}
