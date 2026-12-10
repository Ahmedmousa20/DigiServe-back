using core.Models.Services.Summit.Steps;
using MediatR;

namespace services.Modules.services.Summits.Conferences.Modification.Command.Edit.ConferenceDate;

public record class UpdateConferenceDateCommand : IRequest
{
    public string RequestNumber { get; init; } = default!;
    public required SummitDateModel ConferenceDate { get; set; }
}
