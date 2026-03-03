using CukaiAI.SharedKernel.Entities;

namespace CukaiAI.SharedKernel.Interfaces;

/// <summary>
/// Validates extracted EA form data against known Malaysian tax rules.
/// </summary>
public interface IEAFormValidator
{
    List<ValidationWarning> Validate(ExtractedEAForm form);
}

/// <summary>
/// Represents a validation warning for an extracted field.
/// </summary>
/// <param name="Field">The field name that triggered the warning.</param>
/// <param name="Message">Human-readable warning message.</param>
/// <param name="Severity">Warning severity: High, Medium, Low.</param>
public record ValidationWarning(string Field, string Message, string Severity);
