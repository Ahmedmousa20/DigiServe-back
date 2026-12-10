using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Lookup;

namespace core.Entities.Services.Exhibition.Commercials.New;

[Table(nameof(CommercialLocalPreviousEventLocation), Schema = nameof(Exhibition))]
public class CommercialLocalPreviousEventLocation : TransactionEntityBase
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
    public int FKCommercialId { get; set; }

    [ForeignKey(nameof(FKCommercialId))]
    public Commercial Commercial { get; set; }
}
