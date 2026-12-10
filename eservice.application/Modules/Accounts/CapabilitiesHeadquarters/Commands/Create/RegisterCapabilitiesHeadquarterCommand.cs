using core.Models.Accounts.CapabilitiesHeadquarters.WriteModels;
using core.Models.Services;
using MediatR;

namespace services.Modules.Accounts.CapabilitiesHeadquarters.Commands.Create;

public sealed record RegisterCapabilitiesHeadquarterCommand(WriteCapabilitiesHeadquarterDataModel Model)
    : IRequest<ApplicationRequestResponseModel>;
