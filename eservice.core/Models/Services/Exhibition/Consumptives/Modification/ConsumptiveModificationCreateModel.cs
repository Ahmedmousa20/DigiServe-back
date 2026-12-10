using Core.Entities;
using core.Models.ReplyMessages;
using core.Models.services.Exhibition;
using core.Models.Services.Exhibition.Consumptives.New.WriteModels.Steps;
using core.Models.Services.Exhibition.Modification;

namespace core.Models.Services.Exhibition.Consumptives.Modification;

public class ConsumptiveModificationCreateModel : TransactionEntityBaseWithoutReleations, IModelMarker
{
    public string? NameAr { get; set; } = default!;
    public string? NameEn { get; set; } = default!;

    public string? ServiceNameAr { get; set; } = default!;
    public string? ServiceNameEn { get; set; } = default!;
    public string? StatusNameAr { get; set; } = default!;
    public string? StatusNameEn { get; set; } = default!;
    public string? AssigneeName { get; set; } = default!;
    public string? AssigneeNameAr { get; set; } = default!;
    public int? FKConsumptiveId { get; set; } = default!;

    /// <summary>
    /// هل تعقد الفعاله فى ايام منفصله؟
    /// </summary>
    public bool? IsEventHeldOnSeparateDays { get; set; }

    /// <summary>
    /// اجمالى عدد الايام
    /// </summary>
    public int? TotalDays { get; set; }

    /// <summary>
    /// عدد الحضور
    /// </summary>
    public int AttendeesNumber { get; set; }

    public string? RequestNumber { get; set; } = default!;
    public int FKServiceId { get; set; } = default!;

    // specifiy that the incoming request number is for Consumptive modification or only Consumptive or draft
    public bool? IsModificationRequestNumber { get; set; }

    public ConsumptiveModificationModifiyToggelModel ConsumptiveModifyToggle { get; set; }
    public ConsumptiveModificationPlaceModel ConsumptivePlace { get; set; }
    public ConsumptiveDateModel ConsumptiveDate { get; set; }
    public ExhibitionDeclarationModel Declaration { get; set; }
    public ExhibitionReasonModificationModel ConsumptiveModifyReason { get; set; }
    public ConsumptiveDetailsModel? ConsumptiveDetails { get; set; }
    public ReplyMessageModel? Note { get; set; }
}
