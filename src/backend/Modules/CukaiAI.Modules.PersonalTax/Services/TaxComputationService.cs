using CukaiAI.SharedKernel.Entities;

namespace CukaiAI.Modules.PersonalTax.Services;

public class TaxComputationService
{
    private static readonly (decimal UpperLimit, decimal Rate, decimal BandWidth, decimal CumulativeTax)[] Brackets =
    [
        (5_000m,     0.00m, 5_000m,        0m),
        (20_000m,    0.01m, 15_000m,     150m),
        (35_000m,    0.03m, 15_000m,     600m),
        (50_000m,    0.06m, 15_000m,   1_500m),
        (70_000m,    0.11m, 20_000m,   3_700m),
        (100_000m,   0.19m, 30_000m,   9_400m),
        (400_000m,   0.25m, 300_000m, 84_400m),
        (600_000m,   0.26m, 200_000m, 136_400m),
        (2_000_000m, 0.28m, 1_400_000m, 528_400m),
        (decimal.MaxValue, 0.30m, 0m, 0m)
    ];

    public TaxComputationResult ComputeTax(decimal chargeableIncome)
    {
        if (chargeableIncome <= 0)
        {
            return new TaxComputationResult(0m, 0m, 0m,
            [
                new ComputationStep("Tax", "Chargeable income is zero or negative", 0m, "0")
            ]);
        }

        var steps = new List<ComputationStep>();
        decimal totalTax = 0m;
        decimal taxOnFirstBracket = 0m;
        decimal taxOnRemainder = 0m;
        decimal remaining = chargeableIncome;
        decimal lowerBound = 0m;

        for (int i = 0; i < Brackets.Length; i++)
        {
            var (upperLimit, rate, _, _) = Brackets[i];
            decimal bracketWidth = upperLimit == decimal.MaxValue
                ? remaining
                : upperLimit - lowerBound;

            decimal taxableInBracket = Math.Min(remaining, bracketWidth);

            if (taxableInBracket <= 0)
                break;

            decimal taxInBracket = Math.Round(taxableInBracket * rate, 2);

            string bracketLabel = upperLimit == decimal.MaxValue
                ? $"Above RM{lowerBound:N0}"
                : $"RM{lowerBound:N0} - RM{upperLimit:N0}";

            steps.Add(new ComputationStep(
                $"Bracket {i + 1}",
                $"{bracketLabel} @ {rate * 100:G}%",
                taxInBracket,
                $"{taxableInBracket:N2} x {rate * 100:G}% = {taxInBracket:N2}"));

            remaining -= taxableInBracket;

            if (remaining > 0)
            {
                taxOnFirstBracket += taxInBracket;
            }
            else
            {
                taxOnRemainder = taxInBracket;
                if (taxableInBracket == bracketWidth && i > 0)
                {
                    taxOnFirstBracket += taxInBracket;
                    taxOnRemainder = 0m;
                }
            }

            totalTax += taxInBracket;
            lowerBound = upperLimit;
        }

        steps.Add(new ComputationStep(
            "Total Tax",
            "Sum of all bracket taxes",
            totalTax,
            $"Tax on first bracket: {taxOnFirstBracket:N2} + Tax on remainder: {taxOnRemainder:N2} = {totalTax:N2}"));

        return new TaxComputationResult(taxOnFirstBracket, taxOnRemainder, totalTax, steps);
    }

    public decimal ComputeRebate(decimal chargeableIncome)
    {
        return chargeableIncome <= 35_000m ? 400m : 0m;
    }

    public decimal ComputeTaxPayable(decimal totalTax, decimal rebate, decimal zakat, decimal section110Credits)
    {
        decimal taxAfterRebate = Math.Max(0, totalTax - rebate);
        decimal afterZakat = Math.Max(0, taxAfterRebate - zakat);
        return afterZakat - section110Credits;
    }
}

public record TaxComputationResult(
    decimal TaxOnFirstBracket,
    decimal TaxOnRemainder,
    decimal TotalTax,
    List<ComputationStep> Steps);
