using MediatR;

namespace services.Modules.services.Summits.Conferences.Modification.Command.Edit.ConferenceName;

public record UpdateConferenceNameCommand : IRequest
{
    public string RequestNumber { get; init; } = default!;
    public string NameAr { get; init; } = default!;
    public string? NameEn { get; init; }
    public string? ShortName { get; init; }
}
