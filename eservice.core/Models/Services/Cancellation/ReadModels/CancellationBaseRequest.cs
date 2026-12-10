using Core.Entities;

namespace core.Models.Services.Cancellation.ReadModels;

public sealed class CancellationBaseRequest : TransactionEntityBase, IModelMarker
{
    // مشتركة
    public string RequestNumber { get; set; }
    public int FKServiceId { get; set; }

    // MeetingRequest (and Workshop inherits MeetingRequest)
    public string ApplicationNumber { get; set; }
    public string ProcessInstanceId { get; set; }
    public long LicenceNumber { get; set; }

    public string? ActiveParticipantName { get; set; }

    public int LocalAttendeesNumber { get; set; }
    public int InternationalAttendeesNumber { get; set; }
    public int TotalAttendence => LocalAttendeesNumber + InternationalAttendeesNumber;
    public DateTime IssueDateGregorian { get; set; }
    public DateTime DueDateGregorian { get; set; }
    public DateTime IssueDateHijri { get; set; }
    public DateTime DueDateHijri { get; set; }
    public string Name { get; set; }
    public string NameAr { get; set; }
    public string ShortName { get; set; }
    public DateTime IssueAppointment { get; set; }
    public DateTime DueAppointment { get; set; }

    public string OwnerName { get; set; }

    public string? AttachmentUrl { get; set; }
    public int FKEventManagerId { get; set; }

    public int FKLocationId { get; set; }

    public CancellationLocationReadModel Location { get; set; }
}
