using core.Models.Services.Summit.Steps;
using MediatR;

namespace services.Modules.services.Summits.AccompanyingCommercials.Modification.Command.Edit.AccompanyingCommercialDate;

public record class UpdateAccompanyingCommercialDateCommand : IRequest
{
    public string RequestNumber { get; init; } = default!;
    public required SummitDateModel AccompanyingCommercialDate { get; set; }
}
