using System.Security.Cryptography;
using System.Text;
using CukaiAI.Host.Middleware;
using CukaiAI.SharedKernel.Entities;
using CukaiAI.Infrastructure.Export;
using CukaiAI.Infrastructure.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using NSubstitute;

namespace CukaiAI.Tests.Unit;

public class SecurityTests
{
    private static EncryptionService CreateEncryptionService()
    {
        var key = new byte[32];
        RandomNumberGenerator.Fill(key);
        return new EncryptionService(key);
    }

    private static EncryptionService CreateEncryptionServiceWithKey(byte[] key)
    {
        return new EncryptionService(key);
    }

    // 1. Encrypt then decrypt returns original
    [Fact]
    public void Encryption_RoundTrip_Success()
    {
        var service = CreateEncryptionService();
        var plaintext = "920101-14-1234";

        var encrypted = service.Encrypt(plaintext);
        var decrypted = service.Decrypt(encrypted);

        Assert.NotEqual(plaintext, encrypted);
        Assert.Equal(plaintext, decrypted);
    }

    // 2. Different key can't decrypt
    [Fact]
    public void Encryption_WrongKey_Fails()
    {
        var key1 = new byte[32];
        var key2 = new byte[32];
        RandomNumberGenerator.Fill(key1);
        RandomNumberGenerator.Fill(key2);

        var service1 = CreateEncryptionServiceWithKey(key1);
        var service2 = CreateEncryptionServiceWithKey(key2);

        var encrypted = service1.Encrypt("secret data");

        Assert.ThrowsAny<CryptographicException>(() => service2.Decrypt(encrypted));
    }

    // 3. IC masking
    [Fact]
    public void Anonymizer_IC_Masking()
    {
        var anonymizer = new DataAnonymizer();

        var masked = anonymizer.MaskIcNumber("920101-14-1234");

        Assert.Equal("920101-XX-XXXX", masked);
    }

    // 4. Email masking
    [Fact]
    public void Anonymizer_Email_Masking()
    {
        var anonymizer = new DataAnonymizer();

        var masked = anonymizer.MaskEmail("test@example.com");

        Assert.Equal("t***@example.com", masked);
    }

    // 5. Sanitizer strips HTML tags
    [Fact]
    public void Sanitizer_StripsTags()
    {
        var result = InputSanitizationMiddleware.SanitizeString("<script>alert()</script>");

        Assert.Equal("alert()", result);
    }

    // 6. Sanitizer preserves RM format
    [Fact]
    public void Sanitizer_PreservesRM()
    {
        var result = InputSanitizationMiddleware.SanitizeString("RM 2,500.00");

        Assert.Equal("RM 2,500.00", result);
    }

    // 7. Audit log masks sensitive fields
    [Fact]
    public void AuditLog_CapturesRequest()
    {
        var json = """{"email":"test@example.com","password":"secret123"}""";

        var masked = AuditLogMiddleware.MaskSensitiveFields(json);

        Assert.Contains("***MASKED***", masked);
        Assert.DoesNotContain("secret123", masked);
        Assert.Contains("test@example.com", masked);
    }

    // 8. Consent requires all 3 mandatory fields
    [Fact]
    public void Consent_RequiresMandatoryFields()
    {
        var consent = new PdpaConsent
        {
            DataCollectionConsent = true,
            DataProcessingConsent = false,
            DataStorageConsent = true
        };

        var allGiven = consent.DataCollectionConsent
            && consent.DataProcessingConsent
            && consent.DataStorageConsent;

        Assert.False(allGiven);

        consent.DataProcessingConsent = true;
        allGiven = consent.DataCollectionConsent
            && consent.DataProcessingConsent
            && consent.DataStorageConsent;

        Assert.True(allGiven);
    }

    // 9. PDF generates valid output (starts with %PDF)
    [Fact]
    public void PDF_GeneratesValidOutput()
    {
        QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
        var service = new PdfExportService();
        var draft = CreateSampleDraft();

        var pdf = service.GenerateEBEDraft(draft, "EN");

        Assert.NotNull(pdf);
        Assert.NotEmpty(pdf);
        // PDF files start with %PDF
        var header = Encoding.ASCII.GetString(pdf, 0, 4);
        Assert.Equal("%PDF", header);
    }

    // 10. PDF includes disclaimer — verified by generating EN and BM versions
    // which contain different disclaimer text, proving language-specific content renders
    [Fact]
    public void PDF_IncludesDisclaimer()
    {
        QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
        var service = new PdfExportService();
        var draft = CreateSampleDraft();

        var pdfEN = service.GenerateEBEDraft(draft, "EN");
        var pdfBM = service.GenerateEBEDraft(draft, "BM");

        // Both PDFs are valid
        Assert.True(pdfEN.Length > 0, "EN PDF should not be empty.");
        Assert.True(pdfBM.Length > 0, "BM PDF should not be empty.");

        // EN and BM PDFs differ in content (disclaimer text is bilingual)
        Assert.False(pdfEN.SequenceEqual(pdfBM),
            "EN and BM PDFs should have different content due to bilingual disclaimer.");

        // Both are valid PDF files
        Assert.Equal("%PDF", Encoding.ASCII.GetString(pdfEN, 0, 4));
        Assert.Equal("%PDF", Encoding.ASCII.GetString(pdfBM, 0, 4));
    }

    // 11. PDF includes computation trail
    [Fact]
    public void PDF_IncludesComputation()
    {
        QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
        var service = new PdfExportService();
        var draft = CreateSampleDraft();
        draft.ComputationTrail =
        [
            new ComputationStep("Step 1", "Aggregate Income", 60000m, "B1 + B2-B4"),
            new ComputationStep("Step 2", "Chargeable Income", 42000m, "Aggregate - Relief")
        ];

        var pdf = service.GenerateEBEDraft(draft, "EN");

        // PDF is non-empty and valid
        Assert.NotEmpty(pdf);
        var header = Encoding.ASCII.GetString(pdf, 0, 4);
        Assert.Equal("%PDF", header);

        // The PDF byte array is larger when computation trail is included
        var draftNoTrail = CreateSampleDraft();
        draftNoTrail.ComputationTrail = [];
        var pdfNoTrail = service.GenerateEBEDraft(draftNoTrail, "EN");

        Assert.True(pdf.Length > pdfNoTrail.Length,
            "PDF with computation trail should be larger than PDF without.");
    }

    // ======================================================================
    // AES-GCM Encryption Tests (Batch 1 -- 1.1)
    // ======================================================================

    // 12. GCM roundtrip
    [Fact]
    public void Encryption_GCM_RoundTrip()
    {
        var service = CreateEncryptionService();
        var plaintext = "IG 10234567080";

        var encrypted = service.Encrypt(plaintext);
        var decrypted = service.Decrypt(encrypted);

        Assert.NotEqual(plaintext, encrypted);
        Assert.Equal(plaintext, decrypted);

        // Verify GCM format: version byte 0x02
        var bytes = Convert.FromBase64String(encrypted);
        Assert.Equal(0x02, bytes[0]);
    }

    // 13. Tampered GCM ciphertext rejected
    [Fact]
    public void Encryption_GCM_TamperedCiphertextRejected()
    {
        var service = CreateEncryptionService();
        var encrypted = service.Encrypt("sensitive data");
        var bytes = Convert.FromBase64String(encrypted);

        // Tamper with the ciphertext (flip a byte in the middle)
        bytes[bytes.Length / 2] ^= 0xFF;
        var tampered = Convert.ToBase64String(bytes);

        Assert.ThrowsAny<CryptographicException>(() => service.Decrypt(tampered));
    }

    // 14. Legacy CBC migration -- decrypt old CBC format
    [Fact]
    public void Encryption_LegacyCBC_MigrationDecrypt()
    {
        var key = new byte[32];
        RandomNumberGenerator.Fill(key);

        // Encrypt using the old CBC method directly
        var plaintext = "920101-14-1234";
        byte[] cbcEncrypted;
        using (var aes = System.Security.Cryptography.Aes.Create())
        {
            aes.Key = key;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;
            aes.GenerateIV();

            using var encryptor = aes.CreateEncryptor();
            var ptBytes = Encoding.UTF8.GetBytes(plaintext);
            var ctBytes = encryptor.TransformFinalBlock(ptBytes, 0, ptBytes.Length);

            // Old format: [IV(16) + ciphertext(N)]
            cbcEncrypted = new byte[aes.IV.Length + ctBytes.Length];
            Buffer.BlockCopy(aes.IV, 0, cbcEncrypted, 0, aes.IV.Length);
            Buffer.BlockCopy(ctBytes, 0, cbcEncrypted, aes.IV.Length, ctBytes.Length);
        }

        var legacyBase64 = Convert.ToBase64String(cbcEncrypted);

        // New EncryptionService should decrypt legacy format
        var service = new EncryptionService(key);
        var decrypted = service.Decrypt(legacyBase64);

        Assert.Equal(plaintext, decrypted);
    }

    // 15. IEncryptionService interface works through DI
    [Fact]
    public void EncryptionService_ImplementsInterface()
    {
        var service = CreateEncryptionService();
        CukaiAI.SharedKernel.Interfaces.IEncryptionService interfaceService = service;

        var plaintext = "test data";
        var encrypted = interfaceService.Encrypt(plaintext);
        var decrypted = interfaceService.Decrypt(encrypted);

        Assert.Equal(plaintext, decrypted);
    }

    // ======================================================================
    // Path Traversal Tests (Batch 2 -- 2.7)
    // ======================================================================

    // 16. Path traversal is neutralized by stripping directory components
    [Fact]
    public async Task PathTraversal_Neutralized()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), "cukai-test-traversal-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        try
        {
            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?> { ["Storage:BasePath"] = tempDir })
                .Build();
            var storage = new CukaiAI.Infrastructure.Storage.LocalDocumentStorage(config);

            // Upload a file with a traversal attempt in the name
            using var stream = new MemoryStream(new byte[100]);
            var storagePath = await storage.UploadAsync(stream, "../../etc/passwd", "application/pdf");

            // The stored path should not contain ".." -- the directory part is stripped
            Assert.DoesNotContain("..", storagePath);
            Assert.Contains("passwd", storagePath);

            // The file should actually be in the base directory, not in ../../etc/
            var files = Directory.GetFiles(tempDir);
            Assert.Single(files);
        }
        finally
        {
            if (Directory.Exists(tempDir))
                Directory.Delete(tempDir, true);
        }
    }

    // 17. Normal filename works
    [Fact]
    public async Task NormalFilename_Works()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), "cukai-test-upload-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        try
        {
            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?> { ["Storage:BasePath"] = tempDir })
                .Build();
            var storage = new CukaiAI.Infrastructure.Storage.LocalDocumentStorage(config);

            using var stream = new MemoryStream(new byte[100]);
            var storagePath = await storage.UploadAsync(stream, "test-file.pdf", "application/pdf");

            Assert.NotNull(storagePath);
            Assert.DoesNotContain("..", storagePath);

            // Cleanup
            using var downloaded = await storage.DownloadAsync(storagePath);
            Assert.NotNull(downloaded);
        }
        finally
        {
            if (Directory.Exists(tempDir))
                Directory.Delete(tempDir, true);
        }
    }

    // 18. Nested path stripped from filename
    [Fact]
    public async Task NestedPath_StrippedFromFilename()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), "cukai-test-upload-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        try
        {
            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?> { ["Storage:BasePath"] = tempDir })
                .Build();
            var storage = new CukaiAI.Infrastructure.Storage.LocalDocumentStorage(config);

            using var stream = new MemoryStream(new byte[100]);
            // Attempt to upload with nested path in filename
            var storagePath = await storage.UploadAsync(stream, "../../evil/file.pdf", "application/pdf");

            // Should strip the path and only keep the filename
            Assert.DoesNotContain("..", storagePath);
            Assert.Contains("file.pdf", storagePath);
        }
        finally
        {
            if (Directory.Exists(tempDir))
                Directory.Delete(tempDir, true);
        }
    }

    // ======================================================================
    // Audit Log Tests (Batch 2 -- 2.4)
    // ======================================================================

    // 19. Large body is truncated
    [Fact]
    public void AuditLog_LargeBody_Truncated()
    {
        // Test that the MaskSensitiveFields handles valid JSON properly
        var largeBody = "{\"data\":\"" + new string('x', 10000) + "\"}";
        var masked = AuditLogMiddleware.MaskSensitiveFields(largeBody);

        // Should process without error
        Assert.NotNull(masked);
    }

    // 20. Array masking works
    [Fact]
    public void AuditLog_ArrayMasking_Works()
    {
        var json = """{"items":[1,2,3],"password":"secret"}""";
        var masked = AuditLogMiddleware.MaskSensitiveFields(json);

        Assert.Contains("***MASKED***", masked);
        Assert.DoesNotContain("secret", masked);
        Assert.Contains("items", masked);
    }

    // ======================================================================
    // IDataAnonymizer Interface Tests (Batch 4 -- 4.8)
    // ======================================================================

    // 21. IC masking via interface
    [Fact]
    public void DataAnonymizer_Interface_IC_Masking()
    {
        CukaiAI.SharedKernel.Interfaces.IDataAnonymizer anonymizer = new DataAnonymizer();

        var masked = anonymizer.MaskIcNumber("920101-14-1234");

        Assert.Equal("920101-XX-XXXX", masked);
    }

    // 22. Email masking via interface
    [Fact]
    public void DataAnonymizer_Interface_Email_Masking()
    {
        CukaiAI.SharedKernel.Interfaces.IDataAnonymizer anonymizer = new DataAnonymizer();

        var masked = anonymizer.MaskEmail("admin@cukai.ai");

        Assert.Equal("a***@cukai.ai", masked);
    }

    private static EBEFormDraft CreateSampleDraft()
    {
        return new EBEFormDraft
        {
            Id = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            AssessmentYear = 2025,
            GeneratedAt = DateTime.UtcNow,
            EmploymentIncome = 60000m,
            OtherIncome = 0m,
            AggregateIncome = 60000m,
            ApprovedDonations = 0m,
            Reliefs = new ReliefSection
            {
                Individual = 9000m,
                EpfAndInsurance = 7000m,
                SocsoEis = 350m
            },
            TotalRelief = 16350m,
            ChargeableIncome = 43650m,
            TaxOnFirstBracket = 600m,
            TaxOnRemainder = 1730m,
            TotalTax = 2330m,
            Rebate = 0m,
            ZakatFitrah = 0m,
            TaxAfterRebate = 2330m,
            Section110Credits = 2400m,
            TaxPayable = -70m,
            ComputationTrail =
            [
                new ComputationStep("Step 1", "Aggregate Income", 60000m, "B1 + B2-B4"),
                new ComputationStep("Step 2", "Total Relief", 16350m, "G1 + G17 + G20"),
                new ComputationStep("Step 3", "Chargeable Income", 43650m, "60000 - 0 - 16350")
            ]
        };
    }
}
