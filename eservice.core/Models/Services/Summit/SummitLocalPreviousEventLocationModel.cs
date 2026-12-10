using core.Models.Admin.Lookup;

namespace core.Models.Services.Summit;

public class SummitLocalPreviousEventLocationModel
{
    public int? FkCityId { get; set; }

    /// <summary>
    ///  رقم النسخه
    /// </summary>
    public string? LocalVersionNumber { get; set; }

    /// <summary>
    ///  موعد اقامة الفعاليه ميلادى
    /// </summary>
    public DateTime? LocalEventDateGregorian { get; set; }

    /// <summary>
    ///  موعد اقامة الفعاليه هجري
    /// </summary>
    public string? LocalEventDateHijri { get; set; }

    public LookupModel? City { get; set; }
}
