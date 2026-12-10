using core.Models.Admin.Lookup;

namespace core.Models.Services.Exhibition.Commercials;

public class CommercialInternationalPreviousEventLocationModel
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

    public int? FKCommercialId { get; set; }
    public LookupModel Country { get; set; }
}
