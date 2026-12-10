using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Accounts.Speakers;

namespace core.Entities.Services.Summit;

public class SummitInternalSpeaker : TransactionEntityBase
{
    public string? SpeakerNameAr { get; set; }
    public string? SpeakerNameEn { get; set; }
    public string? Phone { get; set; }
    public int FKSpeakerId { get; set; }

    [ForeignKey(nameof(FKSpeakerId))]
    public Speaker Speaker { get; set; }
}
