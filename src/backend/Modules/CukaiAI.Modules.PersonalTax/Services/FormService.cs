using System.Collections.Concurrent;
using System.Text.Json;
using CukaiAI.Modules.PersonalTax.DTOs;
using CukaiAI.Modules.Documents.DTOs;
using CukaiAI.SharedKernel.Entities;
using CukaiAI.SharedKernel.Interfaces;
using CukaiAI.SharedKernel.Results;

namespace CukaiAI.Modules.PersonalTax.Services;

/// <summary>
/// Orchestrates e-BE form draft generation.
/// </summary>
public class FormService
{
    private readonly IDocumentRepository _documentRepository;
    private readonly ReliefCalculator _reliefCalculator;
    private readonly FieldMapper _fieldMapper;
    private readonly DraftReviewService _reviewService;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false
    };

    private static readonly ConcurrentDictionary<Guid, EBEFormDraft> _drafts = new();

    public FormService(
        IDocumentRepository documentRepository,
        ReliefCalculator reliefCalculator,
        FieldMapper fieldMapper,
        DraftReviewService reviewService)
    {
        _documentRepository = documentRepository;
        _reliefCalculator = reliefCalculator;
        _fieldMapper = fieldMapper;
        _reviewService = reviewService;
    }

    public async Task<Result<EBEFormDraft>> GenerateDraftAsync(
        Guid userId,
        GenerateDraftRequest request,
        CancellationToken ct = default)
    {
        var document = await _documentRepository.GetByIdAsync(request.DocumentId, ct);
        if (document is null)
            return DomainErrors.Document.NotFound(request.DocumentId);

        if (document.UserId != userId)
            return DomainErrors.Document.NotOwned();

        if (string.IsNullOrEmpty(document.ExtractionResultJson))
            return DomainErrors.Document.NotExtracted();

        var extraction = JsonSerializer.Deserialize<ExtractionResultDto>(
            document.ExtractionResultJson, JsonOptions);
        if (extraction is null)
            return DomainErrors.Document.DeserializationFailed();

        var reliefs = _reliefCalculator.CalculateFromEA(extraction.Data);

        if (request.Overrides is not null)
        {
            ApplyOverrides(reliefs, request.Overrides);
        }

        var draftResult = _fieldMapper.MapEAToEBE(extraction.Data, reliefs, request.Donations, request.ZakatFitrah);
        if (draftResult.IsFailure)
            return draftResult.Error;

        var draft = draftResult.Value;
        draft.UserId = userId;

        _drafts[draft.Id] = draft;

        return draft;
    }

    public Task<Result<EBEFormDraft>> GetDraftAsync(Guid userId, Guid draftId, CancellationToken ct = default)
    {
        if (_drafts.TryGetValue(draftId, out var draft) && draft.UserId == userId)
            return Task.FromResult<Result<EBEFormDraft>>(draft);

        return Task.FromResult<Result<EBEFormDraft>>(DomainErrors.Form.DraftNotFound());
    }

    public Task<Result<List<FieldExplanation>>> GetReviewAsync(
        Guid userId, Guid draftId, string language, CancellationToken ct = default)
    {
        if (!_drafts.TryGetValue(draftId, out var draft) || draft.UserId != userId)
            return Task.FromResult<Result<List<FieldExplanation>>>(DomainErrors.Form.DraftNotFound());

        var review = _reviewService.GenerateReview(draft, language);
        return Task.FromResult<Result<List<FieldExplanation>>>(review);
    }

    private static void ApplyOverrides(ReliefSection reliefs, ReliefOverrides overrides)
    {
        if (overrides.Spouse.HasValue) reliefs.Spouse = overrides.Spouse.Value;
        if (overrides.DisabledIndividual.HasValue) reliefs.DisabledIndividual = overrides.DisabledIndividual.Value;
        if (overrides.DisabledSpouse.HasValue) reliefs.DisabledSpouse = overrides.DisabledSpouse.Value;
        if (overrides.EducationFees.HasValue) reliefs.EducationFees = overrides.EducationFees.Value;
        if (overrides.MedicalParents.HasValue) reliefs.MedicalParents = overrides.MedicalParents.Value;
        if (overrides.MedicalSelfSpouseChild.HasValue) reliefs.MedicalSelfSpouseChild = overrides.MedicalSelfSpouseChild.Value;
        if (overrides.DisabledEquipment.HasValue) reliefs.DisabledEquipment = overrides.DisabledEquipment.Value;
        if (overrides.Lifestyle.HasValue) reliefs.Lifestyle = overrides.Lifestyle.Value;
        if (overrides.LifestyleSports.HasValue) reliefs.LifestyleSports = overrides.LifestyleSports.Value;
        if (overrides.Breastfeeding.HasValue) reliefs.Breastfeeding = overrides.Breastfeeding.Value;
        if (overrides.ChildcarePreschool.HasValue) reliefs.ChildcarePreschool = overrides.ChildcarePreschool.Value;
        if (overrides.SSPN.HasValue) reliefs.SSPN = overrides.SSPN.Value;
        if (overrides.HousingLoanInterest.HasValue) reliefs.HousingLoanInterest = overrides.HousingLoanInterest.Value;
        if (overrides.EVChargingFacilities.HasValue) reliefs.EVChargingFacilities = overrides.EVChargingFacilities.Value;
        if (overrides.Child.HasValue) reliefs.Child = overrides.Child.Value;
        if (overrides.PRS.HasValue) reliefs.PRS = overrides.PRS.Value;
        if (overrides.EducationMedicalInsurance.HasValue) reliefs.EducationMedicalInsurance = overrides.EducationMedicalInsurance.Value;
        if (overrides.DomesticTravelExpenses.HasValue) reliefs.DomesticTravelExpenses = overrides.DomesticTravelExpenses.Value;
        if (overrides.ElectricVehicle.HasValue) reliefs.ElectricVehicle = overrides.ElectricVehicle.Value;
    }
}
