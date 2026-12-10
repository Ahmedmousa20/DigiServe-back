using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Lookup;

namespace core.Entities.Services.Summit;

public class SummitInternationalPreviousEventLocation : TransactionEntityBase
{
    public int FkCountryId { get; set; }

    /// <summary>
    ///  رقم النسخه
    /// </summary>
    public string InternationalVersionNumber { get; set; }

    /// <summary>
    ///  موعد اقامة الفعاليه ميلادى
    /// </summary>
    public DateTime InternationalEventDateGregorian { get; set; }

    /// <summary>
    ///  موعد اقامة الفعاليه هجري
    /// </summary>
    public string InternationalEventDateHijri { get; set; }

    [ForeignKey(nameof(FkCountryId))]
    public LookUp Country { get; set; }
}
