namespace core.Models.Setting;

public sealed class SubEnumValueModel : IModelMarker
{
    public new int Id { get; set; }
    public string NameAr { get; set; }
    public string NameEn { get; set; }
    public bool IsActive { get; set; }
    public int FkEnumValueId { get; set; }
}
