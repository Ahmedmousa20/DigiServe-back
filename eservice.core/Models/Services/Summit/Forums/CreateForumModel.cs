using core.Models.Services.Summit.Forum.New.Steps;
using core.Models.Services.Summit.Modification;
using core.Models.Services.Summit.New;
using core.Models.Services.Summit.Steps;

namespace core.Models.Services.Summit.Forums;

public class CreateForumModel : SharedCreateModel
{
    public ForumClassificationAndTitleModel SummitClassificationAndTitle { get; set; }
    public SummitAttendanceModel? SummitAttendance { get; set; }
    public SummitDateModel? SummitDate { get; set; }
    public SummitOwnerAndStaffModel? SummitOwnerAndStaff { get; set; }
    public SummitPlaceModel? SummitPlace { get; set; }
    public ForumParticipantsDataModel? ForumParticipantsData { get; set; }
    public SummitSpeakersParticipantsModel? SummitSpeakersParticipants { get; set; }

    public SummitDetailsModel? SummitDetails { get; set; }
}
