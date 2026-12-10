using core.Models.Accounts.CharitableOrganizations.WriteModels;
using core.Models.Services;
using MediatR;

namespace services.Modules.Accounts.CharitableOrganizations.Commands.Create;

public sealed record RegisterCharitableOrganizationsCommand(WriteCharitableOrganizationsDataModel Model)
    : IRequest<ApplicationRequestResponseModel>;
