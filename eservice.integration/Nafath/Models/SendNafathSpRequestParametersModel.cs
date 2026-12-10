namespace eservice.integration.Nafath.Models;

public sealed record SendNafathSpRequestParametersModel
{
    public string Service { get; set; }
    public string Id { get; set; }
}
