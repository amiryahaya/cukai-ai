using System.Text.RegularExpressions;

namespace CukaiAI.Modules.Chat.Rag;

public static partial class DomainClassifier
{
    public const string CollectionEInvoicing = "cukai-e-invoicing";
    public const string CollectionPersonalTax = "cukai-personal-tax";
    public const string CollectionBusinessTax = "cukai-business-tax";

    private static readonly string[] AllCollections =
        [CollectionEInvoicing, CollectionPersonalTax, CollectionBusinessTax];

    private static readonly string[] EInvoicingKeywords =
    [
        "e-invoice", "e-invois", "myinvois", "einvoice", "e invoice",
        "invois elektronik", "invois digital", "consolidated invoice",
        "self-billed", "ubl 2.1"
    ];

    private static readonly string[] BusinessTaxKeywords =
    [
        "business income", "form b", "capital allowance", "sole proprietor",
        "deduction", "schedule 3", "allowable expense", "non-allowable",
        "business loss", "rental income",
        "perniagaan", "pendapatan perniagaan", "elaun modal",
        "potongan", "peniaga tunggal"
    ];

    private static readonly string[] PersonalTaxKeywords =
    [
        "relief", "form be", "personal tax", "employment income",
        "epf", "pcb", "mtd", "tax rate", "rebate", "filing", "e-filing",
        "efiling", "e filing", "tax bracket", "tax relief",
        "nota penerangan", "borang be",
        "pelepasan", "pelepasan cukai", "pendapatan penggajian",
        "kadar cukai", "rebat", "pemfailan"
    ];

    private static readonly string[] SharedKeywords =
    [
        "penalty", "tin", "mytax", "lhdn", "record keeping",
        "penalti", "denda", "rekod", "hasil"
    ];

    // Pre-compiled regex cache for word-boundary matching
    private static readonly Dictionary<string, Regex> CompiledPatterns = BuildPatternCache();

    private static Dictionary<string, Regex> BuildPatternCache()
    {
        var cache = new Dictionary<string, Regex>();
        var allKeywords = EInvoicingKeywords
            .Concat(BusinessTaxKeywords)
            .Concat(PersonalTaxKeywords)
            .Concat(SharedKeywords);

        foreach (var keyword in allKeywords)
        {
            if (!keyword.Contains(' ') && !keyword.Contains('-') && !keyword.Contains('.'))
            {
                cache[keyword] = new Regex(@$"\b{Regex.Escape(keyword)}\b",
                    RegexOptions.Compiled | RegexOptions.IgnoreCase);
            }
        }

        return cache;
    }

    private static bool ContainsWord(string text, string keyword)
    {
        if (keyword.Contains(' ') || keyword.Contains('-') || keyword.Contains('.'))
            return text.Contains(keyword);

        return CompiledPatterns.TryGetValue(keyword, out var regex)
            ? regex.IsMatch(text)
            : text.Contains(keyword);
    }

    public static List<string> Classify(string question, string? domainHint = null)
    {
        if (!string.IsNullOrWhiteSpace(domainHint))
        {
            var hintCollection = domainHint.Trim().ToLowerInvariant() switch
            {
                "personal-tax" or "personal_tax" or "personaltax" => CollectionPersonalTax,
                "business-tax" or "business_tax" or "businesstax" => CollectionBusinessTax,
                "e-invoicing" or "e_invoicing" or "einvoicing" => CollectionEInvoicing,
                _ => null
            };

            if (hintCollection != null)
                return [hintCollection];
        }

        var lowerQuestion = question.ToLowerInvariant();
        var matched = new HashSet<string>();

        if (EInvoicingKeywords.Any(k => ContainsWord(lowerQuestion, k)))
            matched.Add(CollectionEInvoicing);

        if (BusinessTaxKeywords.Any(k => ContainsWord(lowerQuestion, k)))
            matched.Add(CollectionBusinessTax);

        if (PersonalTaxKeywords.Any(k => ContainsWord(lowerQuestion, k)))
            matched.Add(CollectionPersonalTax);

        if (SharedKeywords.Any(k => ContainsWord(lowerQuestion, k)))
        {
            matched.Add(CollectionPersonalTax);
            matched.Add(CollectionBusinessTax);
        }

        if (matched.Count == 0)
            return AllCollections.ToList();

        return matched.ToList();
    }
}
