using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Lookup;

namespace core.Entities.Services.Exhibition.Commercials.New;

[Table(nameof(CommercialInternationalPreviousEventLocation), Schema = nameof(Exhibition))]
public class CommercialInternationalPreviousEventLocation : TransactionEntityBase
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
    public int FKCommercialId { get; set; }

    [ForeignKey(nameof(FKCommercialId))]
    public Commercial Commercial { get; set; }
}
