using core.Models.Admin.Lookup;

namespace core.Models.Services.Summit;

public class SummitInternationalPreviousEventLocationModel
{
    public int? FkCountryId { get; set; }

    /// <summary>
    ///  رقم النسخه
    /// </summary>
    public string? InternationalVersionNumber { get; set; }

    /// <summary>
    ///  موعد اقامة الفعاليه ميلادى
    /// </summary>
    public DateTime? InternationalEventDateGregorian { get; set; }

    /// <summary>
    ///  موعد اقامة الفعاليه هجري
    /// </summary>
    public string? InternationalEventDateHijri { get; set; }
    public LookupModel? Country { get; set; }
}
