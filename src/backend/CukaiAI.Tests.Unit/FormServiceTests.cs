using System.Text.Json;
using CukaiAI.Modules.Identity.DTOs;
using CukaiAI.Modules.Documents.DTOs;
using CukaiAI.Modules.PersonalTax.DTOs;
using CukaiAI.Modules.Identity.Services;
using CukaiAI.Modules.Documents.Services;
using CukaiAI.Modules.PersonalTax.Services;
using CukaiAI.SharedKernel.Entities;
using CukaiAI.SharedKernel.Enums;
using CukaiAI.SharedKernel.Interfaces;
using NSubstitute;

namespace CukaiAI.Tests.Unit;

/// <summary>
/// Batch 1: FormService ownership and access control tests.
/// </summary>
public class FormServiceTests
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false
    };

    private static FormService CreateService(IDocumentRepository? repo = null)
    {
        repo ??= Substitute.For<IDocumentRepository>();
        var reliefCalculator = new ReliefCalculator();
        var fieldMapper = new FieldMapper(reliefCalculator, new TaxComputationService());
        var reviewService = new DraftReviewService();
        return new FormService(repo, reliefCalculator, fieldMapper, reviewService);
    }

    private static Document CreateExtractedDocument(Guid userId, Guid docId)
    {
        var extraction = new ExtractionResultDto(
            new ExtractedEAForm
            {
                GrossSalary = 84_000m,
                EpfEmployee = 9_240m,
                SocsoEmployee = 300m,
                PcbAmount = 5_040m,
                AssessmentYear = 2024
            },
            []);

        return new Document
        {
            Id = docId,
            UserId = userId,
            Status = DocumentStatus.Extracted,
            StoragePath = "test/path.pdf",
            ContentType = "application/pdf",
            OriginalFileName = "test.pdf",
            ExtractionResultJson = JsonSerializer.Serialize(extraction, JsonOptions)
        };
    }

    // 1. Wrong user returns error on generate
    [Fact]
    public async Task GenerateDraft_WrongUser_ReturnsError()
    {
        var ownerId = Guid.NewGuid();
        var attackerId = Guid.NewGuid();
        var docId = Guid.NewGuid();

        var repo = Substitute.For<IDocumentRepository>();
        repo.GetByIdAsync(docId, Arg.Any<CancellationToken>())
            .Returns(CreateExtractedDocument(ownerId, docId));

        var service = CreateService(repo);

        var result = await service.GenerateDraftAsync(attackerId, new GenerateDraftRequest(docId));

        Assert.True(result.IsFailure);
        Assert.Equal("document.not_owned", result.Error.Code);
    }

    // 2. Owner can generate draft
    [Fact]
    public async Task GenerateDraft_Owner_Succeeds()
    {
        var ownerId = Guid.NewGuid();
        var docId = Guid.NewGuid();

        var repo = Substitute.For<IDocumentRepository>();
        repo.GetByIdAsync(docId, Arg.Any<CancellationToken>())
            .Returns(CreateExtractedDocument(ownerId, docId));

        var service = CreateService(repo);
        var result = await service.GenerateDraftAsync(ownerId, new GenerateDraftRequest(docId));

        Assert.True(result.IsSuccess);
        Assert.Equal(ownerId, result.Value.UserId);
        Assert.Equal(84_000m, result.Value.EmploymentIncome);
    }

    // 3. GetDraft returns error for wrong user
    [Fact]
    public async Task GetDraft_WrongUser_ReturnsError()
    {
        var ownerId = Guid.NewGuid();
        var attackerId = Guid.NewGuid();
        var docId = Guid.NewGuid();

        var repo = Substitute.For<IDocumentRepository>();
        repo.GetByIdAsync(docId, Arg.Any<CancellationToken>())
            .Returns(CreateExtractedDocument(ownerId, docId));

        var service = CreateService(repo);

        // Generate a draft as owner
        var draftResult = await service.GenerateDraftAsync(ownerId, new GenerateDraftRequest(docId));

        // Attacker can't access the draft
        var result = await service.GetDraftAsync(attackerId, draftResult.Value.Id);
        Assert.True(result.IsFailure);
    }

    // 4. GetReview returns error for wrong user
    [Fact]
    public async Task GetReview_WrongUser_ReturnsError()
    {
        var ownerId = Guid.NewGuid();
        var attackerId = Guid.NewGuid();
        var docId = Guid.NewGuid();

        var repo = Substitute.For<IDocumentRepository>();
        repo.GetByIdAsync(docId, Arg.Any<CancellationToken>())
            .Returns(CreateExtractedDocument(ownerId, docId));

        var service = CreateService(repo);

        var draftResult = await service.GenerateDraftAsync(ownerId, new GenerateDraftRequest(docId));

        // Attacker can't access the review
        var result = await service.GetReviewAsync(attackerId, draftResult.Value.Id, "EN");
        Assert.True(result.IsFailure);
    }
}
