using System.Security.Cryptography;
using System.Text;
using CukaiAI.SharedKernel.Interfaces;
using Microsoft.Extensions.Configuration;

namespace CukaiAI.Infrastructure.Security;

/// <summary>
/// AES-256-GCM authenticated encryption service for PII fields at rest.
/// Format: [version(1) + nonce(12) + ciphertext(N) + tag(16)] base64-encoded.
/// Version 0x02 = GCM; legacy version 0x01 (CBC) supported in Decrypt for migration.
/// Key is sourced from configuration: Security:EncryptionKey (32 bytes, base64-encoded).
/// </summary>
public class EncryptionService : IEncryptionService
{
    private readonly byte[] _key;

    private const byte VersionCbc = 0x01;
    private const byte VersionGcm = 0x02;
    private const int NonceSize = 12;  // AES-GCM standard nonce
    private const int TagSize = 16;    // AES-GCM standard tag

    public EncryptionService(IConfiguration configuration)
    {
        var keyBase64 = configuration["Security:EncryptionKey"]
            ?? throw new InvalidOperationException("Security:EncryptionKey is not configured.");

        _key = Convert.FromBase64String(keyBase64);

        if (_key.Length != 32)
            throw new InvalidOperationException("Security:EncryptionKey must be exactly 32 bytes (256 bits) when decoded from base64.");
    }

    /// <summary>
    /// Constructor for testing with explicit key bytes.
    /// </summary>
    public EncryptionService(byte[] key)
    {
        if (key.Length != 32)
            throw new ArgumentException("Key must be exactly 32 bytes (256 bits).", nameof(key));
        _key = key;
    }

    /// <summary>
    /// Encrypts plaintext using AES-256-GCM with a random nonce.
    /// Returns base64 string of [version(1) + nonce(12) + ciphertext(N) + tag(16)].
    /// </summary>
    public string Encrypt(string plaintext)
    {
        if (string.IsNullOrEmpty(plaintext))
            return string.Empty;

        var plaintextBytes = Encoding.UTF8.GetBytes(plaintext);
        var nonce = new byte[NonceSize];
        RandomNumberGenerator.Fill(nonce);

        var ciphertext = new byte[plaintextBytes.Length];
        var tag = new byte[TagSize];

        using var aesGcm = new AesGcm(_key, TagSize);
        aesGcm.Encrypt(nonce, plaintextBytes, ciphertext, tag);

        // Format: [version(1) + nonce(12) + ciphertext(N) + tag(16)]
        var result = new byte[1 + NonceSize + ciphertext.Length + TagSize];
        result[0] = VersionGcm;
        Buffer.BlockCopy(nonce, 0, result, 1, NonceSize);
        Buffer.BlockCopy(ciphertext, 0, result, 1 + NonceSize, ciphertext.Length);
        Buffer.BlockCopy(tag, 0, result, 1 + NonceSize + ciphertext.Length, TagSize);

        return Convert.ToBase64String(result);
    }

    /// <summary>
    /// Decrypts a base64 string. Supports both GCM (v2) and legacy CBC (v1) formats.
    /// </summary>
    public string Decrypt(string ciphertext)
    {
        if (string.IsNullOrEmpty(ciphertext))
            return string.Empty;

        var fullBytes = Convert.FromBase64String(ciphertext);

        if (fullBytes.Length < 2)
            throw new CryptographicException("Invalid ciphertext: too short.");

        return fullBytes[0] switch
        {
            VersionGcm => DecryptGcm(fullBytes),
            VersionCbc => DecryptLegacyCbc(fullBytes),
            _ => DecryptLegacyCbcUnversioned(fullBytes) // Pre-version format (no version byte)
        };
    }

    private string DecryptGcm(byte[] fullBytes)
    {
        // Format: [version(1) + nonce(12) + ciphertext(N) + tag(16)]
        if (fullBytes.Length < 1 + NonceSize + TagSize + 1)
            throw new CryptographicException("Invalid GCM ciphertext: too short.");

        var nonce = new byte[NonceSize];
        Buffer.BlockCopy(fullBytes, 1, nonce, 0, NonceSize);

        var ciphertextLength = fullBytes.Length - 1 - NonceSize - TagSize;
        var ciphertextBytes = new byte[ciphertextLength];
        Buffer.BlockCopy(fullBytes, 1 + NonceSize, ciphertextBytes, 0, ciphertextLength);

        var tag = new byte[TagSize];
        Buffer.BlockCopy(fullBytes, 1 + NonceSize + ciphertextLength, tag, 0, TagSize);

        var plaintextBytes = new byte[ciphertextLength];

        using var aesGcm = new AesGcm(_key, TagSize);
        aesGcm.Decrypt(nonce, ciphertextBytes, tag, plaintextBytes);

        return Encoding.UTF8.GetString(plaintextBytes);
    }

    /// <summary>
    /// Decrypts legacy CBC format with version byte: [0x01 + IV(16) + ciphertext].
    /// </summary>
    private string DecryptLegacyCbc(byte[] fullBytes)
    {
        // Skip version byte, rest is [IV(16) + ciphertext]
        var cbcData = new byte[fullBytes.Length - 1];
        Buffer.BlockCopy(fullBytes, 1, cbcData, 0, cbcData.Length);
        return DecryptCbcCore(cbcData);
    }

    /// <summary>
    /// Decrypts pre-version CBC format (no version byte): [IV(16) + ciphertext].
    /// Used for data encrypted before the versioning scheme was introduced.
    /// </summary>
    private string DecryptLegacyCbcUnversioned(byte[] fullBytes)
    {
        return DecryptCbcCore(fullBytes);
    }

    private string DecryptCbcCore(byte[] data)
    {
        if (data.Length < 17) // 16 bytes IV + at least 1 byte ciphertext
            throw new CryptographicException("Invalid CBC ciphertext: too short.");

        var iv = new byte[16];
        Buffer.BlockCopy(data, 0, iv, 0, 16);

        var ciphertextBytes = new byte[data.Length - 16];
        Buffer.BlockCopy(data, 16, ciphertextBytes, 0, ciphertextBytes.Length);

        using var aes = Aes.Create();
        aes.Key = _key;
        aes.IV = iv;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;

        using var decryptor = aes.CreateDecryptor();
        var plaintextBytes = decryptor.TransformFinalBlock(ciphertextBytes, 0, ciphertextBytes.Length);

        return Encoding.UTF8.GetString(plaintextBytes);
    }
}
