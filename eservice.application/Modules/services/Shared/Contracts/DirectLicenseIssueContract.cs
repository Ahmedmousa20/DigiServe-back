using core.Entities.services;

namespace services.Modules.services.Shared.Contracts;

public class DirectLicenseIssueContract
{
    public ApplicationInboxRequest ApplicationInboxRequest { get; set; }
    public int InternationalAttendeesNumber { get; set; }
    public int LocalAttendeesNumber { get; set; }

    public bool IsAttendanceCountLessThanLimit() => (InternationalAttendeesNumber + LocalAttendeesNumber) <= 50;
}
