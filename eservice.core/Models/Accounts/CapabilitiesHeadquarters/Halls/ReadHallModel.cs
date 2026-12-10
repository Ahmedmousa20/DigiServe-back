namespace core.Models.Accounts.CapabilitiesHeadquarters.Halls;

public sealed class ReadHallModel
{
    /// <summary>
    ///  الاسم بالعربية
    /// </summary>
    public string NameAr { get; set; }

    /// <summary>
    ///  الاسم بالنجليزية
    /// </summary>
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
    public List<HallGalleryModel> HallGalleries { get; set; }
}
