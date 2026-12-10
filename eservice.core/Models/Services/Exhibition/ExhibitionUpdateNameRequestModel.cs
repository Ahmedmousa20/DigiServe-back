namespace core.Models.Services.Exhibition.Commercials.Modification;

public record ExhibitionUpdateNameRequestModel
{
    public string NameAr { get; init; } = default!;
    public string? NameEn { get; init; }
    public string? ShortName { get; init; }
}
