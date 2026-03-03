using CukaiAI.SharedKernel.Interfaces;

namespace CukaiAI.Infrastructure.Security;

/// <summary>
/// Masks PII fields for safe logging. Never log raw PII — always use these methods.
/// Follows PDPA guidelines for minimizing personal data exposure in logs.
/// </summary>
public class DataAnonymizer : IDataAnonymizer
{
    /// <summary>
    /// Masks Malaysian IC number: "920101-14-1234" → "920101-XX-XXXX"
    /// Keeps first 6 digits (date of birth) visible for debugging; masks state code and unique digits.
    /// </summary>
    public string MaskIcNumber(string ic)
    {
        if (string.IsNullOrWhiteSpace(ic))
            return string.Empty;

        // Remove dashes for processing
        var clean = ic.Replace("-", "");

        if (clean.Length < 6)
            return new string('X', ic.Length);

        // Format: first 6 digits visible, rest masked
        var dob = clean[..6];
        return $"{dob}-XX-XXXX";
    }

    /// <summary>
    /// Masks email: "test@example.com" → "t***@example.com"
    /// Shows first character of local part + domain for debugging.
    /// </summary>
    public string MaskEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return string.Empty;

        var atIndex = email.IndexOf('@');
        if (atIndex <= 0)
            return "***@" + email;

        var firstChar = email[0];
        var domain = email[(atIndex)..];
        return $"{firstChar}***{domain}";
    }

    /// <summary>
    /// Masks TIN: "IG 1023456780" → "IG XXXX...XXX80"
    /// Shows prefix and last 2 digits for debugging.
    /// </summary>
    public string MaskTin(string tin)
    {
        if (string.IsNullOrWhiteSpace(tin))
            return string.Empty;

        var trimmed = tin.Trim();
        if (trimmed.Length <= 4)
            return new string('X', trimmed.Length);

        // Find where digits start (after "IG " prefix typically)
        var spaceIndex = trimmed.IndexOf(' ');
        if (spaceIndex < 0 || spaceIndex >= trimmed.Length - 2)
        {
            // No space found or too short after prefix
            var last2 = trimmed[^2..];
            return $"XXXX...XXX{last2}";
        }

        var prefix = trimmed[..spaceIndex];
        var digits = trimmed[(spaceIndex + 1)..];

        if (digits.Length <= 2)
            return $"{prefix} {new string('X', digits.Length)}";

        var lastTwo = digits[^2..];
        return $"{prefix} XXXX...XXX{lastTwo}";
    }
}
