using core.Models.Accounts.TrainingCenters.ReadModels;
using core.Models.Accounts.TrainingCenters.WriteModels;
using Core.SharedModels.Response;
using MediatR;

namespace services.Modules.Accounts.TrainingCenters.Commands.Update;

public sealed record UpdateTrainingCenterCommand(int LinkedAccountId, WriteTrainingCenterDataModel Model)
    : IRequest<ApiResponse<ReadTrainingCenterModel>>;
