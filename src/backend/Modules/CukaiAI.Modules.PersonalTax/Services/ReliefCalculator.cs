using CukaiAI.SharedKernel.Entities;

namespace CukaiAI.Modules.PersonalTax.Services;

public class ReliefCalculator
{
    private const decimal CapIndividual = 9_000m;
    private const decimal CapDisabledIndividual = 6_000m;
    private const decimal CapSpouse = 4_000m;
    private const decimal CapDisabledSpouse = 5_000m;
    private const decimal CapEducationFees = 7_000m;
    private const decimal CapMedicalParents = 8_000m;
    private const decimal CapMedicalSelfSpouseChild = 10_000m;
    private const decimal CapDisabledEquipment = 6_000m;
    private const decimal CapLifestyle = 2_500m;
    private const decimal CapLifestyleSports = 1_000m;
    private const decimal CapBreastfeeding = 1_000m;
    private const decimal CapChildcarePreschool = 3_000m;
    private const decimal CapSSPN = 8_000m;
    private const decimal CapHousingLoanInterest = 7_000m;
    private const decimal CapEVCharging = 2_500m;
    private const decimal CapEpfAndInsurance = 7_000m;
    private const decimal CapPRS = 3_000m;
    private const decimal CapEducationMedicalInsurance = 3_000m;
    private const decimal CapSocsoEis = 350m;
    private const decimal CapDomesticTravel = 1_000m;
    private const decimal CapElectricVehicle = 100_000m;

    public ReliefSection CalculateFromEA(ExtractedEAForm ea)
    {
        var reliefs = new ReliefSection
        {
            Individual = CapIndividual,
            EpfAndInsurance = Math.Min(ea.EpfEmployee ?? 0m, CapEpfAndInsurance),
            SocsoEis = Math.Min((ea.SocsoEmployee ?? 0m) + (ea.EisEmployee ?? 0m), CapSocsoEis)
        };

        return reliefs;
    }

    public decimal CalculateTotal(ReliefSection reliefs)
    {
        return reliefs.Individual
             + reliefs.DisabledIndividual
             + reliefs.Spouse
             + reliefs.DisabledSpouse
             + reliefs.EducationFees
             + reliefs.MedicalParents
             + reliefs.MedicalSelfSpouseChild
             + reliefs.DisabledEquipment
             + reliefs.Lifestyle
             + reliefs.LifestyleSports
             + reliefs.Breastfeeding
             + reliefs.ChildcarePreschool
             + reliefs.SSPN
             + reliefs.HousingLoanInterest
             + reliefs.EVChargingFacilities
             + reliefs.Child
             + reliefs.EpfAndInsurance
             + reliefs.PRS
             + reliefs.EducationMedicalInsurance
             + reliefs.SocsoEis
             + reliefs.DomesticTravelExpenses
             + reliefs.ElectricVehicle;
    }

    public ReliefSection ValidateAndCap(ReliefSection reliefs)
    {
        return new ReliefSection
        {
            Individual = Math.Min(Math.Max(reliefs.Individual, 0m), CapIndividual),
            DisabledIndividual = Math.Min(Math.Max(reliefs.DisabledIndividual, 0m), CapDisabledIndividual),
            Spouse = Math.Min(Math.Max(reliefs.Spouse, 0m), CapSpouse),
            DisabledSpouse = Math.Min(Math.Max(reliefs.DisabledSpouse, 0m), CapDisabledSpouse),
            EducationFees = Math.Min(Math.Max(reliefs.EducationFees, 0m), CapEducationFees),
            MedicalParents = Math.Min(Math.Max(reliefs.MedicalParents, 0m), CapMedicalParents),
            MedicalSelfSpouseChild = Math.Min(Math.Max(reliefs.MedicalSelfSpouseChild, 0m), CapMedicalSelfSpouseChild),
            DisabledEquipment = Math.Min(Math.Max(reliefs.DisabledEquipment, 0m), CapDisabledEquipment),
            Lifestyle = Math.Min(Math.Max(reliefs.Lifestyle, 0m), CapLifestyle),
            LifestyleSports = Math.Min(Math.Max(reliefs.LifestyleSports, 0m), CapLifestyleSports),
            Breastfeeding = Math.Min(Math.Max(reliefs.Breastfeeding, 0m), CapBreastfeeding),
            ChildcarePreschool = Math.Min(Math.Max(reliefs.ChildcarePreschool, 0m), CapChildcarePreschool),
            SSPN = Math.Min(Math.Max(reliefs.SSPN, 0m), CapSSPN),
            HousingLoanInterest = Math.Min(Math.Max(reliefs.HousingLoanInterest, 0m), CapHousingLoanInterest),
            EVChargingFacilities = Math.Min(Math.Max(reliefs.EVChargingFacilities, 0m), CapEVCharging),
            Child = Math.Max(reliefs.Child, 0m),
            EpfAndInsurance = Math.Min(Math.Max(reliefs.EpfAndInsurance, 0m), CapEpfAndInsurance),
            PRS = Math.Min(Math.Max(reliefs.PRS, 0m), CapPRS),
            EducationMedicalInsurance = Math.Min(Math.Max(reliefs.EducationMedicalInsurance, 0m), CapEducationMedicalInsurance),
            SocsoEis = Math.Min(Math.Max(reliefs.SocsoEis, 0m), CapSocsoEis),
            DomesticTravelExpenses = Math.Min(Math.Max(reliefs.DomesticTravelExpenses, 0m), CapDomesticTravel),
            ElectricVehicle = Math.Min(Math.Max(reliefs.ElectricVehicle, 0m), CapElectricVehicle)
        };
    }
}
