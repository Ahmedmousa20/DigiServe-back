using core.Models.Accounts.TrainingCenters.ReadModels;
using Core.SharedModels.Response;
using MediatR;

namespace services.Modules.Accounts.TrainingCenters.Queries.GetByRequestNumber;

public sealed record GetTrainingCenterByRequestNumberQuery(string RequestNumber)
    : IRequest<ApiResponse<ReadTrainingCenterModel>>;
