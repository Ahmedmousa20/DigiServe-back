using core.Models.services.Exhibition.Informatives.Steps;

namespace core.Models.Services.Exhibition.Informatives.New.WriteModels;

public class MigrateInformativeModel : IModelMarker
{
    public DateTime CreationDate { get; set; }
    public string NetCreationUserId { get; set; }
    public string RequestNumber { get; set; }
    public int FKStatusId { get; set; }
    public string ApplicationNumber { get; set; }
    public InformativeMainDataModel? InformativeMainData { get; set; }
    public InformativeAttendanceModel? InformativeAttendance { get; set; }
    public InformativeDateModel? InformativeDate { get; set; }
    public InformativeEventManagerModel? InformativeEventManager { get; set; }
    public InformativePlaceModel? InformativePlace { get; set; }
    public ServiceAttachmentModel? ServiceAttachmentModel { get; set; }

    public TermsAndConditionsAgreementModel? TermsAndConditionsAgreement { get; set; }
}
