using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Services.Exhibition.Informatives.Modification;

namespace core.Entities.Accounts.CapabilitiesHeadquarters.Halls;

[Table(nameof(Hall), Schema = nameof(Accounts))]
public sealed class Hall : TransactionEntityBase
{
    public int FKCapabilitiesHeadquarterId { get; set; }

    /// <summary>
    ///  الاسم بالعربية
    /// </summary>
    [StringLength(250)]
    public string NameAr { get; set; }

    /// <summary>
    ///  الاسم بالنجليزية
    /// </summary>
    [StringLength(250)]
    public string NameEn { get; set; }

    /// <summary>
    /// المساحة الاجمالية
    /// </summary>
    public double TotalArea { get; set; }

    /// <summary>
    /// الطاقة الاستيعابية للاشخاص
    /// </summary>
    public int Capacity { get; set; }

    [ForeignKey(nameof(FKCapabilitiesHeadquarterId))]
    public CapabilitiesHeadquarter CapabilitiesHeadquarter { get; set; }

    public ICollection<HallService> HallServices { get; set; } = new List<HallService>();
    public ICollection<HallFeature> HallFeatures { get; set; } = new List<HallFeature>();

    /// <summary>
    ///  صور القاعة
    /// </summary>
    public ICollection<HallGallery> HallGalleries { get; set; } = new List<HallGallery>();
    public ICollection<InformativeModificationHall> InformativeModificationHalls { get; set; } =
        new List<InformativeModificationHall>();
}
