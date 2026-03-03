using System.Text.Json;
using CukaiAI.SharedKernel.Entities;
using CukaiAI.SharedKernel.Interfaces;

namespace CukaiAI.Infrastructure.Extraction;

/// <summary>
/// Extracts EA form fields from document images using Claude Vision via ILlmService.
/// Uses a carefully crafted prompt to instruct Claude to return JSON matching ExtractedEAForm.
/// </summary>
public class ClaudeVisionExtractor : IDocumentExtractor
{
    private readonly ILlmService _llmService;

    private const string SystemPrompt = """
        You are an EA form (Borang EA / CP8A) data extractor for Malaysian tax documents.
        Extract the following fields from the EA form image and return ONLY a JSON object with these fields:

        {
            "employerName": string or null,
            "employerTin": string or null,
            "employeeName": string or null,
            "employeeIcNumber": string or null,
            "employeeTin": string or null,
            "grossSalary": decimal or null,
            "epfEmployee": decimal or null,
            "socsoEmployee": decimal or null,
            "eisEmployee": decimal or null,
            "pcbAmount": decimal or null,
            "benefitsInKind": decimal or null,
            "vola": decimal or null,
            "taxExemptAllowances": decimal or null,
            "assessmentYear": integer,
            "fieldConfidence": { "fieldName": 0.0-1.0 }
        }

        For each field, provide a confidence score (0.0-1.0) in the fieldConfidence dictionary.
        Use 0.9+ for clearly readable fields, 0.5-0.9 for partially readable, below 0.5 for uncertain.

        Important field mappings:
        - "Pendapatan Kasar" maps to grossSalary (e-BE B1: Employment income)
        - "KWSP (EPF)" maps to epfEmployee (e-BE G17: EPF relief)
        - "PERKESO (SOCSO)" maps to socsoEmployee (e-BE G20: SOCSO relief, max RM350/month)
        - "PCB/MTD" maps to pcbAmount (e-BE B22: Payments made)
        - "SIP/EIS" maps to eisEmployee
        - "Manfaat Berupa Barangan (BIK)" maps to benefitsInKind
        - "VOLA" maps to vola

        Return ONLY valid JSON, no markdown formatting, no explanation.
        """;

    public ClaudeVisionExtractor(ILlmService llmService)
    {
        _llmService = llmService;
    }

    public async Task<ExtractedEAForm> ExtractEAFormAsync(Stream documentStream, string contentType, CancellationToken ct = default)
    {
        // Convert document to base64 for vision API
        using var memoryStream = new MemoryStream();
        await documentStream.CopyToAsync(memoryStream, ct);
        var base64Content = Convert.ToBase64String(memoryStream.ToArray());

        // Format as Claude Vision API image content block
        var mediaType = contentType switch
        {
            "image/jpeg" => "image/jpeg",
            "image/png" => "image/png",
            "application/pdf" => "application/pdf",
            _ => contentType
        };

        var userMessage = $"[image:data:{mediaType};base64,{base64Content}]\nExtract all fields from this EA form document.";

        var response = await _llmService.GenerateAsync(
            new LlmRequest(SystemPrompt, userMessage, Temperature: 0.1f), ct);

        return ParseResponse(response.Content);
    }

    private static ExtractedEAForm ParseResponse(string jsonResponse)
    {
        // Clean up response in case it has markdown code blocks
        var cleaned = jsonResponse.Trim();
        if (cleaned.StartsWith("```json"))
            cleaned = cleaned["```json".Length..];
        if (cleaned.StartsWith("```"))
            cleaned = cleaned["```".Length..];
        if (cleaned.EndsWith("```"))
            cleaned = cleaned[..^"```".Length];
        cleaned = cleaned.Trim();

        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true
        };

        return JsonSerializer.Deserialize<ExtractedEAForm>(cleaned, options)
            ?? throw new InvalidOperationException("Failed to parse EA form extraction response.");
    }
}
