using core.Models.services.Meetings.New.WriteModels;
using Core.Entities.Auth;

namespace core.Models.services.Meetings.New.ReadModels;

public sealed record MeetingRequestOwnerDataReadModel : MeetingRequestOwnerDataModel
{
    public MeetingRequestOwnerDataReadModel(MeetingRequestOwnerDataModel original)
        : base(original) { }

    public MeetingRequestOwnerDataReadModel() { }

    public UserProfile CreationUser { get; set; }
    public EventManagerModel EventManager { get; set; }
}
