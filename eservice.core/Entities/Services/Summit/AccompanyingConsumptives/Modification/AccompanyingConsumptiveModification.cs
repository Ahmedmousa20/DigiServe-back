using System.ComponentModel.DataAnnotations.Schema;
using core.Entities.Services.Summit.AccompanyingConsumptives.New;

namespace core.Entities.Services.Summit.AccompanyingConsumptives.Modification;

/// <summary>
/// Represents an edit request for an Commercial exhibition,
/// capturing modification reasons, confirmations, and updated venue details.
/// </summary>
[Table(nameof(AccompanyingConsumptiveModification), Schema = nameof(Summit))]
public class AccompanyingConsumptiveModification : EditedSummitRequest
{
    /// <summary>
    ///  تاريخ البداية - ميلادي
    /// </summary>
    public DateTime IssueDateGregorian { get; set; }

    /// <summary>
    ///  تاريخ النهاية - ميلادي
    /// </summary>
    public DateTime DueDateGregorian { get; set; }

    /// <summary>
    ///  تاريخ البداية - هجري
    /// </summary>
    public string? IssueDateHijri { get; set; }

    /// <summary>
    ///  تاريخ النهاية - هجري
    /// </summary>
    public string? DueDateHijri { get; set; }

    /// <summary>
    /// The identifier of the related AccompanyingConsumptive Summit entity.
    /// </summary>
    public int FKAccompanyingConsumptiveId { get; set; }

    /// <summary>
    /// The Commercial exhibition associated with this modification request.
    /// </summary>
    [ForeignKey(nameof(FKAccompanyingConsumptiveId))]
    public AccompanyingConsumptive AccompanyingConsumptive { get; set; }

    public ICollection<AccompanyingConsumptiveModificationHall> Halls { get; set; } =
        new List<AccompanyingConsumptiveModificationHall>();
}
