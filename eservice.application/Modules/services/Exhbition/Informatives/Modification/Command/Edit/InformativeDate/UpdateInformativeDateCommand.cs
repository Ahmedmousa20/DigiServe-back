using core.Models.services.Exhibition.Informatives.Steps;
using MediatR;

namespace services.Modules.services.Exhbition.Informatives.Modification.Command.Edit.InformativeDate;

public record class UpdateInformativeDateCommand : IRequest
{
    public string RequestNumber { get; init; } = default!;
    public required InformativeDateModel InformativeDate { get; set; }
}
