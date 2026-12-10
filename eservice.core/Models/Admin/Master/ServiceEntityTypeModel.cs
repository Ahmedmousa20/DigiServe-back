namespace core.Models.Admin.Master;

public class ServiceEntityTypeModel : IModelMarker
{
    public int FkServiceId { get; set; }
    public int FkEntityTypeId { get; set; }
    public DateTime CreationDate = DateTime.Now;

    //  public Service? Service { get; set; }
    //public EntityTypeModel? EntityType { get; set; }
}
