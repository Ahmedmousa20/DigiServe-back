using System.ComponentModel.DataAnnotations.Schema;
using core.Entities.Lookup;

namespace core.Entities.Services.Summit.Seminars.New;

[Table(nameof(SeminarLocalPreviousEventLocation), Schema = nameof(Summit))]
public class SeminarLocalPreviousEventLocation : SummitLocalPreviousEventLocation
{
    public int FkCityId { get; set; }

    /// <summary>
    ///  رقم النسخه
    /// </summary>
    public string LocalVersionNumber { get; set; }

    /// <summary>
    ///  موعد اقامة الفعاليه ميلادى
    /// </summary>
    public DateTime LocalEventDateGregorian { get; set; }

    /// <summary>
    ///  موعد اقامة الفعاليه هجري
    /// </summary>
    public string LocalEventDateHijri { get; set; }

    [ForeignKey(nameof(FkCityId))]
    public LookUp City { get; set; }
    public int FKSeminarId { get; set; }

    [ForeignKey(nameof(FKSeminarId))]
    public Seminar Seminar { get; set; }
}
