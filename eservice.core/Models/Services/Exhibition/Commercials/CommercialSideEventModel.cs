namespace core.Models.Services.Exhibition.Commercials;

public class CommercialSideEventModel
{
    public string Name { get; set; }
    public string? DocId { get; set; }
    public string? DocName { get; set; }
    public string Description { get; set; }

    public int? FKCommercialId { get; set; }
}
