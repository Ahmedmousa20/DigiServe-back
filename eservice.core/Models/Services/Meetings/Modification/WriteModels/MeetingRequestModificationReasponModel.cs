using System.ComponentModel.DataAnnotations;

namespace core.Models.Services.Meetings.Modification.WriteModels;

public sealed class MeetingRequestModificationReasonModel
{
    /// <summary>
    ///   سبب التعديل
    /// </summary>
    [StringLength(4000)]
    public string EditReason { get; set; }
    [StringLength(4000)]
    public string? Note { get; set; }

    public MeetingRequestModificationReasonModel(string editReason)
    {
        EditReason = editReason;
    }
}
