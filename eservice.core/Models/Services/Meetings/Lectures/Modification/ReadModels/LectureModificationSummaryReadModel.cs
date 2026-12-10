using core.Models.Services.RequestActionLogs;

namespace core.Models.Services.Meetings.Lectures.Modification.ReadModels;

public sealed class LectureModificationSummaryReadModel
{
    public int Id { get; set; }
    public string RequestNumber { get; set; } = default!;
    public long LicenceNumber { get; set; }

    public ModificationBaseRequestReadModel BaseRequest { get; set; } = new();
    public LectureModificationReadModel Modification { get; set; } = new();
    public List<RequestActionLogModel> RequestActionLogs { get; set; } = new();
}
