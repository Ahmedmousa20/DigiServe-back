using core.Models.Accounts.Speakers.ReadModels;

namespace core.Models.Services.Summit;

public class SummitInternalSpeakerModel
{
    public string? SpeakerNameAr { get; set; }
    public string? SpeakerNameEn { get; set; }
    public string? Phone { get; set; }
    public int? FKSpeakerId { get; set; }
    public ReadSpeakerModel Speaker { get; set; }
}
