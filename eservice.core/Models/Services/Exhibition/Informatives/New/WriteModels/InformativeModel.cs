using Core.Entities;
using core.Models.Services;
using core.Models.services.Exhibition.Informatives.Steps;

namespace core.Models.services.Exhibition.Informatives;

public class InformativeModel : TransactionEntityBaseWithoutReleations
{
    public string? RequestNumber { get; set; }
    public InformativeMainDataModel? InformativeMainData { get; set; }
    public InformativeAttendanceModel? InformativeAttendance { get; set; }
    public InformativeDateModel? InformativeDate { get; set; }
    public InformativeEventManagerModel? InformativeEventManager { get; set; }
    public InformativePlaceModel? InformativePlace { get; set; }
    public ServiceAttachmentModel? ServiceAttachmentModel { get; set; }

    public TermsAndConditionsAgreementModel? TermsAndConditionsAgreement { get; set; }
}
