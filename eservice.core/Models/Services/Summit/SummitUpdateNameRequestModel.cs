namespace core.Models.Services.Summit;

public record SummitUpdateNameRequestModel
{
    public string NameAr { get; init; } = default!;
    public string? NameEn { get; init; }
    public string? ShortName { get; init; }
}
