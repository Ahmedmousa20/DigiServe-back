using System.ComponentModel.DataAnnotations.Schema;
using core.Entities.Services.Summit.AccompanyingCommercials.New;

namespace core.Entities.Services.Summit.AccompanyingCommercials.Modification;

/// <summary>
/// Represents an edit request for an AccompanyingCommercial Summit,
/// capturing modification reasons, confirmations, and updated venue details.
/// </summary>
[Table(nameof(AccompanyingCommercialModification), Schema = nameof(Summit))]
public class AccompanyingCommercialModification : EditedSummitRequest
{

    /// <summary>
    /// The identifier of the related AccompanyingCommercial Summit entity.
    /// </summary>
    public int FKAccompanyingCommercialId { get; set; }
    /// <summary>
    /// The AccompanyingCommercial Summit associated with this modification request.
    /// </summary>
    [ForeignKey(nameof(FKAccompanyingCommercialId))]
    public AccompanyingCommercial AccompanyingCommercial { get; set; }

    public ICollection<AccompanyingCommercialModificationHall> Halls { get; set; } = new List<AccompanyingCommercialModificationHall>();
}

