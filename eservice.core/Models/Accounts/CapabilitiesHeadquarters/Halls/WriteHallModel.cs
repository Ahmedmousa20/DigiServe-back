using System.ComponentModel.DataAnnotations;

namespace core.Models.Accounts.CapabilitiesHeadquarters.Halls;

public sealed class WriteHallModel
{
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

    /// <summary>
    ///  صور القاعة
    /// </summary>
    public List<string> HallPhotoIds { get; set; }
    public List<HallGalleryModel> HallGalleries { get; set; }

}
