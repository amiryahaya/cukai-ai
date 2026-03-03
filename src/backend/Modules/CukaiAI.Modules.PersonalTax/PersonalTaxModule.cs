using System.Security.Claims;
using CukaiAI.Modules.PersonalTax.DTOs;
using CukaiAI.Modules.PersonalTax.Services;
using CukaiAI.Modules.Identity.Services;
using CukaiAI.SharedKernel.Extensions;
using CukaiAI.SharedKernel.Interfaces;
using CukaiAI.SharedKernel.Results;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CukaiAI.Modules.PersonalTax;

public class PersonalTaxModule : IModule
{
    public static IServiceCollection AddModule(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<FormService>();
        services.AddSingleton<TaxComputationService>();
        services.AddSingleton<ReliefCalculator>();
        services.AddSingleton<FieldMapper>();
        services.AddSingleton<DraftReviewService>();
        return services;
    }

    public static IEndpointRouteBuilder MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        MapFormEndpoints(endpoints);
        MapExportEndpoints(endpoints);
        return endpoints;
    }

    private static void MapFormEndpoints(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/forms")
            .RequireAuthorization();

        group.MapPost("/generate-draft", async (
            GenerateDraftRequest request,
            FormService formService,
            FeatureGateService featureGateService,
            IUsageTracker usageTracker,
            ClaimsPrincipal user,
            HttpContext context,
            CancellationToken ct) =>
        {
            var userIdResult = user.GetUserId();
            if (userIdResult.IsFailure)
                return userIdResult.Error.ToProblemDetailsResult(context);

            var userId = userIdResult.Value;

            var gate = await featureGateService.CanGenerateFormAsync(userId, ct);
            if (gate.IsFailure)
                return gate.Error.ToProblemDetailsResult(context);

            var result = await formService.GenerateDraftAsync(userId, request, ct);
            if (result.IsFailure)
                return result.Error.ToProblemDetailsResult(context);

            await usageTracker.IncrementFormUsageAsync(userId, ct);

            return Results.Created($"/api/forms/{result.Value.Id}", result.Value);
        });

        group.MapGet("/{id:guid}", async (
            Guid id,
            FormService formService,
            ClaimsPrincipal user,
            HttpContext context,
            CancellationToken ct) =>
        {
            var userIdResult = user.GetUserId();
            if (userIdResult.IsFailure)
                return userIdResult.Error.ToProblemDetailsResult(context);

            var result = await formService.GetDraftAsync(userIdResult.Value, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : result.Error.ToProblemDetailsResult(context);
        });

        group.MapGet("/{id:guid}/review", async (
            Guid id,
            string? language,
            FormService formService,
            ClaimsPrincipal user,
            HttpContext context,
            CancellationToken ct) =>
        {
            var userIdResult = user.GetUserId();
            if (userIdResult.IsFailure)
                return userIdResult.Error.ToProblemDetailsResult(context);

            var lang = language ?? "EN";
            var result = await formService.GetReviewAsync(userIdResult.Value, id, lang, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : result.Error.ToProblemDetailsResult(context);
        });
    }

    private static void MapExportEndpoints(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/export")
            .RequireAuthorization();

        group.MapGet("/forms/{id:guid}/pdf", async (
            Guid id,
            string? language,
            FormService formService,
            IPdfExportService pdfExportService,
            FeatureGateService featureGateService,
            ClaimsPrincipal user,
            HttpContext context,
            CancellationToken ct) =>
        {
            var userIdResult = user.GetUserId();
            if (userIdResult.IsFailure)
                return userIdResult.Error.ToProblemDetailsResult(context);

            var userId = userIdResult.Value;
            var lang = language ?? "EN";

            var gate = await featureGateService.CanExportPdfAsync(userId, ct);
            if (gate.IsFailure)
                return gate.Error.ToProblemDetailsResult(context);

            var result = await formService.GetDraftAsync(userId, id, ct);
            if (result.IsFailure)
                return result.Error.ToProblemDetailsResult(context);

            var draft = result.Value;
            var pdfBytes = pdfExportService.GenerateEBEDraft(draft, lang);

            return Results.File(pdfBytes, "application/pdf",
                $"CukaiAI-eBE-Draft-YA{draft.AssessmentYear}-{DateTime.UtcNow:yyyyMMdd}.pdf");
        });
    }
}
