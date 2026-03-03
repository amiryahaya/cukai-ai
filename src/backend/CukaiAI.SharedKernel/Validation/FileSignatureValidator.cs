namespace CukaiAI.SharedKernel.Validation;

public static class FileSignatureValidator
{
    private static readonly Dictionary<string, byte[][]> Signatures = new(StringComparer.OrdinalIgnoreCase)
    {
        ["image/jpeg"] = [new byte[] { 0xFF, 0xD8, 0xFF }],
        ["image/png"] = [new byte[] { 0x89, 0x50, 0x4E, 0x47 }],
        ["application/pdf"] = [new byte[] { 0x25, 0x50, 0x44, 0x46 }]
    };

    public static bool IsValidSignature(Stream fileStream, string contentType)
    {
        if (!Signatures.TryGetValue(contentType, out var validSignatures))
            return false;

        var originalPosition = fileStream.Position;
        try
        {
            fileStream.Position = 0;
            var maxLen = validSignatures.Max(s => s.Length);
            var header = new byte[maxLen];
            var bytesRead = fileStream.Read(header, 0, maxLen);

            return validSignatures.Any(sig =>
                bytesRead >= sig.Length && header.AsSpan(0, sig.Length).SequenceEqual(sig));
        }
        finally
        {
            fileStream.Position = originalPosition;
        }
    }
}
