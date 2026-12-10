namespace core.Models.Services.Meetings.Modification.WriteModels;

public class MeetingRequestModificationGeneralDataModel : IModelMarker
{
    public int? Id { get; set; }
    public string? RequestNumber { get; set; }

    /// <summary>
    ///  The foreign key identifier for the meeting associated with this master request such as (workshop,conference,..etc).
    /// </summary>
    public int FKParentId { get; set; }
    public bool IsPlaceChanged { get; set; } = false;
    public bool IsDateChanged { get; set; } = false;
}
