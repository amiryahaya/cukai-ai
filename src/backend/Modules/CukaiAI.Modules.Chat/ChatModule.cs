using System.Security.Claims;
using CukaiAI.Modules.Chat.DTOs;
using CukaiAI.Modules.Chat.Services;
using CukaiAI.Modules.Identity.Services;
using CukaiAI.SharedKernel.Extensions;
using CukaiAI.SharedKernel.Interfaces;
using CukaiAI.SharedKernel.Results;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CukaiAI.Modules.Chat;

public class ChatModule : IModule
{
    private const int MaxQuestionLength = 2000;

    public static IServiceCollection AddModule(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<RagEngine>();
        return services;
    }

    public static IEndpointRouteBuilder MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/chat")
            .RequireAuthorization();

        group.MapPost("/ask", async (
            ChatRequest request,
            RagEngine ragEngine,
            FeatureGateService featureGateService,
            IUsageTracker usageTracker,
            ClaimsPrincipal user,
            HttpContext context,
            CancellationToken ct) =>
        {
            if (string.IsNullOrWhiteSpace(request.Question))
                return DomainErrors.Chat.QuestionRequired().ToProblemDetailsResult(context);

            if (request.Question.Length > MaxQuestionLength)
                return DomainErrors.Chat.QuestionTooLong(MaxQuestionLength).ToProblemDetailsResult(context);

            var userIdResult = user.GetUserId();
            if (userIdResult.IsFailure)
                return userIdResult.Error.ToProblemDetailsResult(context);

            var userId = userIdResult.Value;

            var gate = await featureGateService.CanAskQueryAsync(userId, ct);
            if (gate.IsFailure)
                return gate.Error.ToProblemDetailsResult(context);

            var language = request.Language;
            if (string.IsNullOrWhiteSpace(language))
            {
                language = user.FindFirstValue("language") ?? "EN";
            }

            var chatRequest = new ChatRequest(request.Question, request.Domain, language);
            var response = await ragEngine.AskAsync(chatRequest, ct);

            await usageTracker.IncrementQueryUsageAsync(userId, ct);

            return Results.Ok(response);
        });

        return endpoints;
    }
}
