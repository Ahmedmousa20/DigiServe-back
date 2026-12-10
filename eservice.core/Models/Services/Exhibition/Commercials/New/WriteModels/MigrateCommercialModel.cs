using core.Models.Services.Exhibition.Commercials.New.WriteModels.Steps;

namespace core.Models.Services.Exhibition.Commercials.New.WriteModels;

public class MigrateCommercialModel : IModelMarker
{
    public DateTime CreationDate { get; set; }
    public string NetCreationUserId { get; set; }
    public string RequestNumber { get; set; }
    public int FKStatusId { get; set; }
    public string ApplicationNumber { get; set; }
    public CommercialClassificationAndTitleModel? CommercialClassificationAndTitle { get; set; }
    public CommercialAttendanceModel? CommercialAttendance { get; set; }
    public CommercialDateModel? CommercialDate { get; set; }
    public CommercialOwnerAndStaffModel? CommercialOwnerAndStaff { get; set; }
    public CommercialPlaceModel? CommercialPlace { get; set; }
    public CommercialParticipantsDataModel? CommercialParticipantsData { get; set; }
    public ServiceAttachmentModel ServiceAttachmentModel { get; set; }
    public TermsAndConditionsAgreementModel? TermsAndConditionsAgreement { get; set; }
}
