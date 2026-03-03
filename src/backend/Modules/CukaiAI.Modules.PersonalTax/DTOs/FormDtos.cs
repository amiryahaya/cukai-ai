using System.ComponentModel.DataAnnotations;
using CukaiAI.SharedKernel.Entities;

namespace CukaiAI.Modules.PersonalTax.DTOs;

public record GenerateDraftRequest(
    [Required] Guid DocumentId,
    ReliefOverrides? Overrides = null,
    [Range(0, 100000)] decimal Donations = 0m,
    [Range(0, 100000)] decimal ZakatFitrah = 0m);

public record ReliefOverrides(
    [Range(0, 100000)] decimal? Spouse = null,
    [Range(0, 100000)] decimal? DisabledIndividual = null,
    [Range(0, 100000)] decimal? DisabledSpouse = null,
    [Range(0, 100000)] decimal? EducationFees = null,
    [Range(0, 100000)] decimal? MedicalParents = null,
    [Range(0, 100000)] decimal? MedicalSelfSpouseChild = null,
    [Range(0, 100000)] decimal? DisabledEquipment = null,
    [Range(0, 100000)] decimal? Lifestyle = null,
    [Range(0, 100000)] decimal? LifestyleSports = null,
    [Range(0, 100000)] decimal? Breastfeeding = null,
    [Range(0, 100000)] decimal? ChildcarePreschool = null,
    [Range(0, 100000)] decimal? SSPN = null,
    [Range(0, 100000)] decimal? HousingLoanInterest = null,
    [Range(0, 100000)] decimal? EVChargingFacilities = null,
    [Range(0, 100000)] decimal? Child = null,
    [Range(0, 100000)] decimal? PRS = null,
    [Range(0, 100000)] decimal? EducationMedicalInsurance = null,
    [Range(0, 100000)] decimal? DomesticTravelExpenses = null,
    [Range(0, 100000)] decimal? ElectricVehicle = null);

