using CukaiAI.SharedKernel.Interfaces;
using CukaiAI.SharedKernel.Extensions;
using CukaiAI.Modules.Documents.Services;
using CukaiAI.Modules.Documents.DTOs;
using CukaiAI.Modules.Identity.Services;
using CukaiAI.SharedKernel.Results;
using CukaiAI.SharedKernel.Enums;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CukaiAI.Modules.Documents;

public class DocumentsModule : IModule
{
    public static IServiceCollection AddModule(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<DocumentService>();
        return services;
    }

    public static IEndpointRouteBuilder MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/documents")
            .RequireAuthorization();

        group.MapPost("/upload", UploadAsync)
            .DisableAntiforgery();

        group.MapGet("/", GetAllAsync);
        group.MapGet("/{id:guid}", GetByIdAsync);
        group.MapGet("/{id:guid}/extraction", GetExtractionAsync);
        group.MapPost("/{id:guid}/extract", ExtractAsync);

        return endpoints;
    }

    private static async Task<IResult> UploadAsync(
        IFormFile file,
        int assessmentYear,
        string documentType,
        HttpContext context,
        DocumentService documentService,
        FeatureGateService featureGateService,
        IUsageTracker usageTracker,
        CancellationToken ct)
    {
        var userIdResult = context.User.GetUserId();
        if (userIdResult.IsFailure)
            return userIdResult.Error.ToProblemDetailsResult(context);

        var userId = userIdResult.Value;

        // Atomic: increment first, reject if over limit
        var gate = await featureGateService.CanUploadDocumentAsync(userId, ct);
        if (gate.IsFailure)
            return gate.Error.ToProblemDetailsResult(context);

        if (file is null || file.Length == 0)
            return DomainErrors.Document.NoFileProvided().ToProblemDetailsResult(context);

        if (!Enum.TryParse<DocumentType>(documentType, ignoreCase: true, out var docType))
            return DomainErrors.Document.InvalidDocumentType(documentType).ToProblemDetailsResult(context);

        using var stream = file.OpenReadStream();
        var result = await documentService.UploadAsync(
            userId, stream, file.FileName, file.ContentType, assessmentYear, docType, ct);

        if (result.IsFailure)
            return result.Error.ToProblemDetailsResult(context);

        await usageTracker.IncrementDocumentUsageAsync(userId, ct);

        var dto = MapToDto(result.Value);
        return Results.Created($"/api/documents/{result.Value.Id}", dto);
    }

    private static async Task<IResult> GetAllAsync(
        HttpContext context,
        DocumentService documentService,
        CancellationToken ct)
    {
        var userIdResult = context.User.GetUserId();
        if (userIdResult.IsFailure)
            return userIdResult.Error.ToProblemDetailsResult(context);

        var result = await documentService.GetAllAsync(userIdResult.Value, ct);

        if (result.IsFailure)
            return result.Error.ToProblemDetailsResult(context);

        var dtos = result.Value.Select(MapToDto).ToList();
        return Results.Ok(dtos);
    }

    private static async Task<IResult> GetByIdAsync(
        Guid id,
        HttpContext context,
        DocumentService documentService,
        CancellationToken ct)
    {
        var userIdResult = context.User.GetUserId();
        if (userIdResult.IsFailure)
            return userIdResult.Error.ToProblemDetailsResult(context);

        var result = await documentService.GetByIdAsync(userIdResult.Value, id, ct);

        return result.IsSuccess
            ? Results.Ok(MapToDto(result.Value))
            : result.Error.ToProblemDetailsResult(context);
    }

    private static async Task<IResult> GetExtractionAsync(
        Guid id,
        HttpContext context,
        DocumentService documentService,
        CancellationToken ct)
    {
        var userIdResult = context.User.GetUserId();
        if (userIdResult.IsFailure)
            return userIdResult.Error.ToProblemDetailsResult(context);

        var result = await documentService.GetExtractionAsync(userIdResult.Value, id, ct);

        return result.IsSuccess
            ? Results.Ok(result.Value)
            : result.Error.ToProblemDetailsResult(context);
    }

    private static async Task<IResult> ExtractAsync(
        Guid id,
        HttpContext context,
        DocumentService documentService,
        CancellationToken ct)
    {
        var userIdResult = context.User.GetUserId();
        if (userIdResult.IsFailure)
            return userIdResult.Error.ToProblemDetailsResult(context);

        var result = await documentService.ExtractAsync(userIdResult.Value, id, ct);

        return result.IsSuccess
            ? Results.Ok(result.Value)
            : result.Error.ToProblemDetailsResult(context);
    }

    private static DocumentDto MapToDto(CukaiAI.SharedKernel.Entities.Document doc) =>
        new(Id: doc.Id, FileName: doc.OriginalFileName, ContentType: doc.ContentType,
            FileSizeBytes: doc.FileSizeBytes, DocumentType: doc.DocumentType.ToString(),
            Status: doc.Status.ToString(), AssessmentYear: doc.AssessmentYear, CreatedAt: doc.CreatedAt);
}
