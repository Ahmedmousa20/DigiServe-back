using core.Models.EditServices.Exhibition.LicensingOfficerEditRequest;
using MediatR;

namespace services.Modules.services.Exhbition.Informatives.New.Commands.UpdateInternal;

public sealed record UpdateInformativeInternalCommand(InformativeDetailsModel Model) : IRequest;
