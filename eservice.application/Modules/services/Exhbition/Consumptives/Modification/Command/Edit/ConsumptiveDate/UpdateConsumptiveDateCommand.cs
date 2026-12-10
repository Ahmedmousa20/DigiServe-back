using core.Models.Services.Exhibition.Consumptives.New.WriteModels.Steps;
using MediatR;

namespace services.Modules.services.Exhbition.Consumptives.Modification.Command.Edit.ConsumptiveDate;

public record class UpdateConsumptiveDateCommand : IRequest
{
    public string RequestNumber { get; init; } = default!;
    public required ConsumptiveDateModel ConsumptiveDate { get; set; }
}
