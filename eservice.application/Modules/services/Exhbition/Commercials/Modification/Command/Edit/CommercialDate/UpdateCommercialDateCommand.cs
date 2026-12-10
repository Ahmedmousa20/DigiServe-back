using core.Models.Services.Exhibition.Commercials.New.WriteModels.Steps;
using MediatR;

namespace services.Modules.services.Exhbition.Commercials.Modification.Command.Edit.CommercialDate;

public record class UpdateCommercialDateCommand : IRequest
{
    public string RequestNumber { get; init; } = default!;
    public required CommercialDateModel CommercialDate { get; set; }
}
