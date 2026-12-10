using Core.Entities;
using core.Models.Services.Exhibition.Consumptives.New.WriteModels.Steps;

namespace core.Models.Services.Exhibition.Consumptives.Modification;

//: ExhibitionModificationRequestModel
public class ConsumptiveModificationModel : TransactionEntityBaseWithoutReleations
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
    public int? FKConsumptiveId { get; set; } = default!;
    public int? DurationDays { get; set; } = default!;
    public int? LocalAttendeesNumber { get; set; }
    public int? InternationalAttendeesNumber { get; set; }

    public ConsumptiveModificationModifiyToggelModel ConsumptiveModifiyToggel { get; set; }
    public ConsumptiveModificationPlaceModel ConsumptiveModificationPlace { get; set; }
    public ConsumptiveDateModel ConsumptiveDate { get; set; }
}
