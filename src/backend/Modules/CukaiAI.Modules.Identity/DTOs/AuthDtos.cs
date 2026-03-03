using System.ComponentModel.DataAnnotations;

namespace CukaiAI.Modules.Identity.DTOs;

public record RegisterRequest(
    [Required][EmailAddress][MaxLength(256)] string Email,
    [Required][MinLength(8)][MaxLength(128)] string Password,
    string? FullName,
    string Language = "EN");

public record LoginRequest(
    [Required][EmailAddress][MaxLength(256)] string Email,
    [Required][MaxLength(128)] string Password);

public record AuthResponse(
    string AccessToken,
    string RefreshToken,
    DateTime ExpiresAt,
    UserDto User);

public record UserDto(
    Guid Id,
    string Email,
    string? FullName,
    string Language);

public record UpdateLanguageRequest([Required] string Language);

public record UpdateProfileRequest(string? FullName);
