namespace core.Models.Services.Meetings.Modification.WriteModels;

public sealed record MeetingModifyToggle
{
    public bool IsDateChanged { get; set; }
    public bool IsPlaceChanged { get; set; }
}
