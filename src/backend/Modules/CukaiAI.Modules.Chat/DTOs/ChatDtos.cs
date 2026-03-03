using System.ComponentModel.DataAnnotations;

namespace CukaiAI.Modules.Chat.DTOs;

public record ChatRequest(
    [Required][MaxLength(2000)] string Question,
    string? Domain = null,
    string? Language = null);

public record ChatResponse(string Answer, List<Citation> Citations, string Confidence, string Disclaimer);

public record Citation(string SourceFile, string? SourceUrl);
