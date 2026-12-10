using MediatR;

namespace services.Modules.services.Summits.AccompanyingCommercials.Modification.Command.Edit.AccompanyingCommercialName;

public record UpdateAccompanyingCommercialNameCommand : IRequest
{
    public string RequestNumber { get; init; } = default!;
    public string NameAr { get; init; } = default!;
    public string? NameEn { get; init; }
    public string? ShortName { get; init; }
}
