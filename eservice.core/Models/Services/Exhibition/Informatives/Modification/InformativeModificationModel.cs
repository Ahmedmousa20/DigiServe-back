using Core.Entities;
using Core.Entities.Auth;
using core.Models.Admin.Master;
using core.Models.Payments;
using core.Models.Services.Exhibition.Informatives.Modification;
using core.Models.services.Exhibition.Informatives.Steps;
using core.Models.Services.RequestActionLogs;

namespace core.Models.EditServices.Exhibition.EditedInformative;

//: ExhibitionModificationRequestModel
public class InformativeModificationModel : TransactionEntityBaseWithoutReleations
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
    public int? InformativeId { get; set; } = default!;
    public int? DurationDays { get; set; } = default!;
    public bool? IsDateChanged { get; set; } = false;
    public bool? IsPlaceChanged { get; set; } = false;
    public string SiteClassificationAr { get; set; }
    public string SiteClassificationEn { get; set; }
    public InformativeModificationPlaceModel informativePlaceModel { get; set; }
    public InformativeDateModel informativeDateModel { get; set; }
    public ServiceModel? Service { get; set; }
    public UserProfile? CreationUser { get; set; }
    public InvoiceModel? Invoice { get; set; }
    public List<RequestActionLogModel>? RequestActionLogs { get; set; }
}
