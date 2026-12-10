namespace core.Models.Payments;

public record WriteServicePriceModel : IModelMarker
{
    public int Id { get; set; }
    public double New { get; set; }
    public double ModificatonDate { get; set; }
    public double ModificatonLocation { get; set; }
    public double Cancellation { get; set; }
    public bool? Local { get; set; }
    public int WeekDurationInDays { get; set; }
    public int NumberOfWeeks { get; set; }
    public int FkServiceId { get; set; }
}
