using core.Models.services.Meetings.New.WriteModels;

namespace core.Models.services.Meetings.New.ReadModels;

public sealed record MeetingRequestDataReadModel : MeetingRequestDataModel
{
    public MeetingRequestDataReadModel(MeetingRequestDataModel original)
        : base(original) { }

    public MeetingRequestDataReadModel() { }
}
