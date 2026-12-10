using core.Models.Services.Summit.Steps;
using MediatR;

namespace services.Modules.services.Summits.AccompanyingConsumptives.Modification.Command.Edit.AccompanyingConsumptiveDate;

public record class UpdateAccompanyingConsumptiveDateCommand : IRequest
{
    public string RequestNumber { get; init; } = default!;
    public required SummitDateModel AccompanyingConsumptiveDate { get; set; }
}
