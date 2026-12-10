using MediatR;

namespace services.Modules.services.Summits.AccompanyingConsumptives.Modification.Command.Edit.AccompanyingConsumptiveName;

public record UpdateAccompanyingConsumptiveNameCommand : IRequest
{
    public string RequestNumber { get; init; } = default!;
    public string NameAr { get; init; } = default!;
    public string? NameEn { get; init; }
    public string? ShortName { get; init; }
}
