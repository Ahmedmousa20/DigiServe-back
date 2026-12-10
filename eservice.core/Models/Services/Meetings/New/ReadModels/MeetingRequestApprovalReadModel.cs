using core.Models.services.Meetings.New.WriteModels;

namespace core.Models.services.Meetings.New.ReadModels;

public sealed record MeetingRequestApprovalReadModel : MeetingRequestApprovalModel
{
    public MeetingRequestApprovalReadModel(MeetingRequestApprovalModel original)
        : base(original) { }

    public MeetingRequestApprovalReadModel() { }
}
