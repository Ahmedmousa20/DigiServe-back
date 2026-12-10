using MediatR;

namespace services.Modules.services.Summits.Seminars.Modification.Command.Edit.SeminarName;

public record UpdateSeminarNameCommand : IRequest
{
    public string RequestNumber { get; init; } = default!;
    public string NameAr { get; init; } = default!;
    public string? NameEn { get; init; }
    public string? ShortName { get; init; }
}
