namespace core.Models.Services.Exhibition.Informatives.Modification;

public record UpdateNameRequestModel
{
    public string NameAr { get; init; } = default!;
    public string? NameEn { get; init; }
}
