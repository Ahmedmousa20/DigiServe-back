using core.Models.Accounts.TrainingCenters.ReadModels;
using Core.SharedModels.Response;
using MediatR;

namespace services.Modules.Accounts.TrainingCenters.Queries.GetByLinkedAccountId;

public sealed record GetTrainingCenterByLinkedAccountIdQuery(int LinkedAccountId)
    : IRequest<ApiResponse<ReadTrainingCenterModel>>;
