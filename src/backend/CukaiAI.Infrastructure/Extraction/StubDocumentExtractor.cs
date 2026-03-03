using CukaiAI.SharedKernel.Entities;
using CukaiAI.SharedKernel.Interfaces;

namespace CukaiAI.Infrastructure.Extraction;

/// <summary>
/// Stub extractor that returns sample EA form data for testing and development.
/// Replace with ClaudeVisionExtractor when Claude Vision API is available.
/// </summary>
public class StubDocumentExtractor : IDocumentExtractor
{
    public Task<ExtractedEAForm> ExtractEAFormAsync(Stream documentStream, string contentType, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();

        var result = new ExtractedEAForm
        {
            EmployerName = "Syarikat Contoh Sdn Bhd",
            EmployerTin = "C 2012345678",
            EmployeeName = "Ahmad bin Abdullah",
            EmployeeIcNumber = "850101-14-5678",
            EmployeeTin = "IG 10234567080",

            GrossSalary = 84000.00m,        // RM7,000/month x 12
            EpfEmployee = 9240.00m,          // 11% of gross
            SocsoEmployee = 236.40m,         // RM19.70/month x 12
            EisEmployee = 94.80m,            // RM7.90/month x 12
            PcbAmount = 5280.00m,            // PCB/MTD
            BenefitsInKind = 2400.00m,       // BIK
            Vola = 0.00m,                    // No VOLA
            TaxExemptAllowances = 6000.00m,  // Tax exempt allowances

            AssessmentYear = 2024,
            FieldConfidence = new Dictionary<string, double>
            {
                ["employerName"] = 0.95,
                ["employerTin"] = 0.92,
                ["employeeName"] = 0.97,
                ["employeeIcNumber"] = 0.96,
                ["employeeTin"] = 0.93,
                ["grossSalary"] = 0.98,
                ["epfEmployee"] = 0.97,
                ["socsoEmployee"] = 0.94,
                ["eisEmployee"] = 0.91,
                ["pcbAmount"] = 0.96,
                ["benefitsInKind"] = 0.88,
                ["vola"] = 0.90,
                ["taxExemptAllowances"] = 0.85,
                ["assessmentYear"] = 0.99
            }
        };

        return Task.FromResult(result);
    }
}
