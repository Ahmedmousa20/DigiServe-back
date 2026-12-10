using core.Models.Services.Exhibition.Summits.New.WriteModels.Steps;
using core.Models.Services.Summit.AccompanyingCommercial.New.Steps;
using core.Models.Services.Summit.Modification;
using core.Models.Services.Summit.New;
using core.Models.Services.Summit.Steps;

namespace core.Models.Services.Summit.AccompanyingCommercial.New;

public class CreateAccompanyingCommercialModel : SharedCreateModel
{
    public SummitClassificationAndTitleModel? SummitClassificationAndTitle { get; set; }

    public SummitAttendanceModel? SummitAttendance { get; set; }
    public SummitDateModel? SummitDate { get; set; }
    public SummitOwnerAndStaffModel? SummitOwnerAndStaff { get; set; }
    public SummitPlaceModel? SummitPlace { get; set; }
    public AccompanyingCommercialParticipantsDataModel? AccompanyingCommercialParticipantsData { get; set; }
    public SummitSpeakersParticipantsModel? SummitSpeakersParticipants { get; set; }
    public SummitDetailsModel? SummitDetails { get; set; }
}
