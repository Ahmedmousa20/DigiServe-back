using Core.Entities;
using core.Models.Services.Exhibition.Consumptives.Modification;
using core.Models.Services.Exhibition.Consumptives.New.WriteModels.Steps;

namespace core.Models.Services.Exhibition.Consumptives.New.WriteModels;

public class CreateConsumptiveModel : TransactionEntityBaseWithoutReleations
{
    public string? RequestNumber { get; set; }
    public ConsumptiveClassificationAndTitleModel? ConsumptiveClassificationAndTitle { get; set; }
    public ConsumptiveAttendanceModel? ConsumptiveAttendance { get; set; }
    public ConsumptiveDateModel? ConsumptiveDate { get; set; }
    public ConsumptiveOwnerAndStaffModel? ConsumptiveOwnerAndStaff { get; set; }
    public ConsumptivePlaceModel? ConsumptivePlace { get; set; }
    public ConsumptiveParticipantsDataModel? ConsumptiveParticipantsData { get; set; }
    public ServiceAttachmentModel ServiceAttachmentModel { get; set; }
    public TermsAndConditionsAgreementModel? TermsAndConditionsAgreement { get; set; }
    public ConsumptiveDetailsModel? ConsumptiveDetails { get; set; }
}
