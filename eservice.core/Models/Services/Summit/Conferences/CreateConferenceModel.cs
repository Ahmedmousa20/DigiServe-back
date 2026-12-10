using core.Models.Services.Summit.Conference.New.Steps;
using core.Models.Services.Summit.Modification;
using core.Models.Services.Summit.New;
using core.Models.Services.Summit.Steps;

namespace core.Models.Services.Summit.Conferences;

public class CreateConferenceModel : SharedCreateModel
{
    public ConferenceClassificationAndTitleModel SummitClassificationAndTitle { get; set; }
    public SummitAttendanceModel? SummitAttendance { get; set; }
    public SummitDateModel? SummitDate { get; set; }
    public SummitOwnerAndStaffModel? SummitOwnerAndStaff { get; set; }
    public SummitPlaceModel? SummitPlace { get; set; }
    public ConferenceParticipantsDataModel? ConferenceParticipantsData { get; set; }
    public SummitSpeakersParticipantsModel? SummitSpeakersParticipants { get; set; }
    public SummitDetailsModel? SummitDetails { get; set; }
}
