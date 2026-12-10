using core.Models.Services.Exhibition.Commercials.Modification;
using core.Models.Services.Exhibition.Commercials.New.WriteModels.Steps;
using Core.Entities;

namespace core.Models.Services.Exhibition.Commercials.New.ReadModels;

public class CommercialReadModel : TransactionEntityBaseWithoutReleations
{
    public string? RequestNumber { get; set; }
    public CommercialClassificationAndTitleModel? CommercialClassificationAndTitle { get; set; }
    public CommercialAttendanceModel? CommercialAttendance { get; set; }
    public CommercialDateModel? CommercialDate { get; set; }
    public CommercialOwnerAndStaffModel? CommercialOwnerAndStaff { get; set; }
    public CommercialPlaceModel? CommercialPlace { get; set; }
    public CommercialParticipantsDataModel? CommercialParticipantsData { get; set; }
    public ServiceAttachmentModel ServiceAttachmentModel { get; set; }
    public TermsAndConditionsAgreementModel? TermsAndConditionsAgreement { get; set; }
    public CommercialDetailsModel? CommercialDetails { get; set; }
}
