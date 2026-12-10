using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Lookup;

namespace core.Entities.Services.Summit;

public class SummitLocalPreviousEventLocation : TransactionEntityBase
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
}
