using Core.Entities;
using core.Models.EditServices.Exhibition.LicensingOfficerEditRequest;
using core.Models.services.Exhibition.Informatives.Steps;

namespace core.Models.Services.Exhibition.Informatives.New.ReadModels;

public class InformativeReadModel : TransactionEntityBaseWithoutReleations
{
    public string? RequestNumber { get; set; }
    public InformativeMainDataModel? InformativeMainData { get; set; }
    public InformativeAttendanceModel? InformativeAttendance { get; set; }
    public InformativeDateModel? InformativeDate { get; set; }
    public InformativeEventManagerModel? InformativeEventManager { get; set; }
    public InformativePlaceModel? InformativePlace { get; set; }
    public ServiceAttachmentModel? ServiceAttachmentModel { get; set; }

    public TermsAndConditionsAgreementModel? TermsAndConditionsAgreement { get; set; }
    public InformativeDetailsModel? InformativeDetails { get; set; }
}
