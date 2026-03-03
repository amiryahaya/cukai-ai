namespace CukaiAI.SharedKernel.Interfaces;

/// <summary>
/// Masks PII fields for safe logging. Never log raw PII — always use these methods.
/// </summary>
public interface IDataAnonymizer
{
    string MaskIcNumber(string ic);
    string MaskEmail(string email);
    string MaskTin(string tin);
}
