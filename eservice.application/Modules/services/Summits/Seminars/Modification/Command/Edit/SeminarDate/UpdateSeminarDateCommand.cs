using core.Models.Services.Summit.Steps;
using MediatR;

namespace services.Modules.services.Summits.Seminars.Modification.Command.Edit.SeminarDate;

public record class UpdateSeminarDateCommand : IRequest
{
    public string RequestNumber { get; init; } = default!;
    public required SummitDateModel SeminarDate { get; set; }
}
