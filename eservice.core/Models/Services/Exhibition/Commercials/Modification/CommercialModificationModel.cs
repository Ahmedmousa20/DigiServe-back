using Core.Entities;
using core.Models.Services.Exhibition.Commercials.New.WriteModels.Steps;

namespace core.Models.Services.Exhibition.Commercials.Modification;

//: ExhibitionModificationRequestModel
public class CommercialModificationModel : TransactionEntityBaseWithoutReleations
{
    public string? NameAr { get; set; } = default!;
    public string? NameEn { get; set; } = default!;

    public string? ServiceNameAr { get; set; } = default!;
    public string? ServiceNameEn { get; set; } = default!;
    public string? StatusNameAr { get; set; } = default!;
    public string? StatusNameEn { get; set; } = default!;
    public string? AssigneeName { get; set; } = default!;
    public string? AssigneeNameAr { get; set; } = default!;
    public string? RequestNumber { get; set; } = default!;
    public int FKServiceId { get; set; } = default!;
    public int? FKCommercialId { get; set; } = default!;
    public int? DurationDays { get; set; } = default!;
    public int? LocalAttendeesNumber { get; set; }
    public int? InternationalAttendeesNumber { get; set; }

    public CommercialModificationModifiyToggelModel CommercialModifiyToggel { get; set; }
    public CommercialModificationPlaceModel CommercialModificationPlace { get; set; }
    public CommercialDateModel CommercialDate { get; set; }
}
