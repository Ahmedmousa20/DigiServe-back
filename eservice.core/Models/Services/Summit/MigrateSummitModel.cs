using core.Models.Services.Summit.AccompanyingCommercial.New.Steps;
using core.Models.Services.Summit.Steps;

namespace core.Models.Services.Summit;

public class MigrateSummitModel : IModelMarker
{
    public DateTime CreationDate { get; set; }
    public string NetCreationUserId { get; set; }
    public string RequestNumber { get; set; }
    public int FKStatusId { get; set; }
    public string ApplicationNumber { get; set; }
    public SummitAttendanceModel? SummitAttendance { get; set; }
    public SummitDateModel? SummitDate { get; set; }
    public SummitOwnerAndStaffModel? SummitOwnerAndStaff { get; set; }
    public SummitPlaceModel? SummitPlace { get; set; }
    public AccompanyingCommercialParticipantsDataModel? AccompanyingCommercialParticipantsData { get; set; }
    public SummitSpeakersParticipantsModel? SummitSpeakersParticipants { get; set; }
    public ServiceAttachmentModel ServiceAttachmentModel { get; set; }
    public TermsAndConditionsAgreementModel? TermsAndConditionsAgreement { get; set; }
}
