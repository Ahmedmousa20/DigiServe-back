using MediatR;

namespace services.Modules.services.Exhbition.Commercials.Modification.Command.Edit.CommercialName;

public record UpdateInformativeNameCommand : IRequest
{
    public string RequestNumber { get; init; } = default!;
    public string NameAr { get; init; } = default!;
    public string? NameEn { get; init; }
    public string? ShortName { get; init; }
}
