using core.Models.Accounts.TrainingCenters.WriteModels;
using core.Models.Services;
using MediatR;

namespace services.Modules.Accounts.TrainingCenters.Commands.Register;

public sealed record RegisterTrainingCenterCommand(WriteTrainingCenterDataModel Model) : IRequest<ApplicationRequestResponseModel>;
