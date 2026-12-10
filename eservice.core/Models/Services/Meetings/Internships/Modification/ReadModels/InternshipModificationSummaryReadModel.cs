using core.Models.Services.Meetings.Workshops.Modification.ReadModels;

namespace core.Models.Services.Meetings.Internships.Modification.ReadModels;

public sealed class InternshipModificationSummaryReadModel
{
    public int Id { get; set; }
    public string RequestNumber { get; set; } = default!;
    public long LicenceNumber { get; set; }

    public ModificationBaseRequestReadModel BaseRequest { get; set; } = new();
    public InternshipModificationReadModel Modification { get; set; } = new();
}
