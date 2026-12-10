namespace core.Models.Services.Exhibition.Consumptives.New;

public class ConsumptiveSideEventModel
{
    public string Name { get; set; }
    public string? DocId { get; set; }
    public string? DocName { get; set; }
    public string Description { get; set; }

    public int? FKConsumptiveId { get; set; }
}
