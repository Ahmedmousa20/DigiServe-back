using System.Text.Json.Serialization;
using Core.Entities;
using core.Models.ReplyMessages;
using core.Models.services.Summit.Modification;
using core.Models.Services.Summit.Steps;

namespace core.Models.Services.Summit.Modification;

public class SummitModificationCreateModel : TransactionEntityBaseWithoutReleations, IModelMarker
{
    public string? NameAr { get; set; } = default!;
    public string? NameEn { get; set; } = default!;

    public string? ServiceNameAr { get; set; } = default!;
    public string? ServiceNameEn { get; set; } = default!;
    public string? StatusNameAr { get; set; } = default!;
    public string? StatusNameEn { get; set; } = default!;
    public string? AssigneeName { get; set; } = default!;
    public string? AssigneeNameAr { get; set; } = default!;
    public int? DurationDays { get; set; } = default!;
    public int? LocalAttendeesNumber { get; set; }
    public int? InternationalAttendeesNumber { get; set; }
    public string? RequestNumber { get; set; } = default!;
    public int FKServiceId { get; set; } = default!;

    // specifiy that the incoming request number is for commercial modification or only Commercial or draft
    public bool? IsModificationRequestNumber { get; set; }
    public SummitDeclarationModel Declaration { get; set; }

    [JsonPropertyName("summitModifyToggle")]
    public SummitModificationModifiyToggelModel SummitModifyToggle { get; set; }
    public SummitModificationPlaceModel SummitPlace { get; set; }
    public SummitDateModel SummitDate { get; set; }
    public SummitReasonModificationModel SummitModifyReason { get; set; }
    public SummitDetailsModel? SummitDetails { get; set; }
    public ReplyMessageModel? Note { get; set; }
}
