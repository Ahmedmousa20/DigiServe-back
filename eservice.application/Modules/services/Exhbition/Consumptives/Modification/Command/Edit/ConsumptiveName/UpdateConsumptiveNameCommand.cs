using MediatR;

namespace services.Modules.services.Exhbition.Consumptives.Modification.Command.Edit.ConsumptiveName;

public record UpdateConsumptiveNameCommand : IRequest
{
    public string RequestNumber { get; init; } = default!;
    public string NameAr { get; init; } = default!;
    public string? NameEn { get; init; }
    public string? ShortName { get; init; }
}
