using System.ComponentModel.DataAnnotations.Schema;
using Core.Models;

namespace core.Entities.Accounts.CapabilitiesHeadquarters.Halls;

[Table(nameof(HallGallery), Schema = nameof(Accounts))]
public sealed class HallGallery : TransactionEntityBaseModel
{
    public int FkHallId { get; set; }
    public string PhotoId { get; set; }

    [ForeignKey(nameof(FkHallId))]
    public Hall Hall { get; set; }
}
