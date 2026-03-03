using CukaiAI.Modules.Chat.Rag;

namespace CukaiAI.Tests.Unit;

/// <summary>
/// Tests for DomainClassifier word-boundary matching to prevent false positives.
/// </summary>
public class DomainClassifierTests
{
    // 1. "printing" should NOT match keyword "tin"
    [Fact]
    public void Classify_Printing_DoesNotMatchTin()
    {
        var result = DomainClassifier.Classify("I'm printing my tax form");

        // "printing" contains "tin" substring but word boundary should prevent match
        // Should fall through to all collections (no keyword match)
        Assert.Equal(3, result.Count);
    }

    // 2. "interesting" should NOT match keyword "tin"
    [Fact]
    public void Classify_Interesting_DoesNotMatchTin()
    {
        var result = DomainClassifier.Classify("This is an interesting topic");

        // Should fall through to all collections
        Assert.Equal(3, result.Count);
    }

    // 3. Actual "tin" keyword DOES match
    [Fact]
    public void Classify_TIN_MatchesSharedKeyword()
    {
        var result = DomainClassifier.Classify("How do I get my TIN number?");

        // "tin" as a word should match shared keywords → personal + business
        Assert.Contains(DomainClassifier.CollectionPersonalTax, result);
        Assert.Contains(DomainClassifier.CollectionBusinessTax, result);
    }

    // 4. Multi-word keywords still work (e.g. "e-invoice")
    [Fact]
    public void Classify_EInvoice_MatchesEInvoicing()
    {
        var result = DomainClassifier.Classify("How do I submit an e-invoice?");

        Assert.Contains(DomainClassifier.CollectionEInvoicing, result);
    }

    // 5. "form be" should match personal tax, not business tax
    [Fact]
    public void Classify_FormBE_MatchesPersonalTax()
    {
        var result = DomainClassifier.Classify("How do I file form be?");

        Assert.Contains(DomainClassifier.CollectionPersonalTax, result);
    }

    // 6. "filing" should NOT match on substring (e.g. "profiling")
    [Fact]
    public void Classify_Profiling_DoesNotMatchFiling()
    {
        var result = DomainClassifier.Classify("Data profiling techniques");

        // "profiling" should not match "filing" keyword
        Assert.Equal(3, result.Count);
    }

    // 7. Domain hint overrides keyword matching
    [Fact]
    public void Classify_DomainHint_Overrides()
    {
        var result = DomainClassifier.Classify("What is the penalty?", "e-invoicing");

        // Despite "penalty" being a shared keyword, the hint forces e-invoicing only
        Assert.Single(result);
        Assert.Contains(DomainClassifier.CollectionEInvoicing, result);
    }
}
