using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;

namespace core.Entities.Setting;

[Table("EventReport", Schema = "Setting")]
public class EventReport : TransactionEntityBase
{
    public string RequestNumber { get; set; }
    public string? ApplicationNumber { get; set; }
    public int LocalAttendees { get; set; }
    public int InternationalAttendees { get; set; }
    public int ParticipatingCountries { get; set; }
    public int ServiceId { get; set; }
    public string Activities { get; set; }
    public string Notes { get; set; }
    public string Challenges { get; set; }
    public string? FacebookAccountLink { get; set; }
    public string? XAccountLink { get; set; }
    public string? LinkedenAccountLink { get; set; }
    public string? YoutubeAccountLink { get; set; }
}
