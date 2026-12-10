namespace Core.Models.Admin.Master;

public class RateModel : IModelMarker
{
    public int Id { get; set; }

    public int? RateNumber { get; set; }

    public string? Reason { get; set; }

    public bool? IsActive { get; set; } = true;

    public DateTime? CreationDate { get; set; } = DateTime.Now;
}
