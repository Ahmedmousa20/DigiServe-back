using core.Models.Services.Meetings.Modification.ReadModels;
using core.Models.Services.Meetings.Workshops.Modification.ReadModels;
using core.Models.Services.RequestActionLogs;

namespace core.Models.Services.Meetings.Gatherings.Modification.ReadModels;

public sealed class GatheringModificationSummaryReadModel
{
    public int Id { get; set; }
    public string RequestNumber { get; set; } = default!;
    public long LicenceNumber { get; set; }

    public ModificationBaseRequestReadModel BaseRequest { get; set; } = new();
    public MeetingModificationReadModel Modification { get; set; } = new();
    public List<RequestActionLogModel> RequestActionLogs { get; set; } = new();
}
