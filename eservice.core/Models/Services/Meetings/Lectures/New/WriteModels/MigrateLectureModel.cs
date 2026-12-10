using core.Models.Services.Meetings.Lectures.New.ReadModels;

namespace core.Models.Services.Meetings.Lectures.New.WriteModels;

public class MigrateLectureModel : MigrateMettingModel
{
    public ExternalSpeakerModel? MeetingHostExternalSpeakerModel { get; set; }
}
