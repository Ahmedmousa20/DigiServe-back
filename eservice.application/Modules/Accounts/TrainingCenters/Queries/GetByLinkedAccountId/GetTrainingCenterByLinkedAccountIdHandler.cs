using AutoMapper;
using core.Models.Accounts.TrainingCenters.ReadModels;
using Core.SharedModels.Response;
using infra.Repository.Modules.Accounts.TrainingCenters;
using MediatR;

namespace services.Modules.Accounts.TrainingCenters.Queries.GetByLinkedAccountId;

internal sealed class GetTrainingCenterByLinkedAccountIdHandler(
    ITrainingCenterRepository trainingCenterRepository,
    IMapper mapper
) : IRequestHandler<GetTrainingCenterByLinkedAccountIdQuery, ApiResponse<ReadTrainingCenterModel>>
{
    public async Task<ApiResponse<ReadTrainingCenterModel>> Handle(
        GetTrainingCenterByLinkedAccountIdQuery request,
        CancellationToken cancellationToken
    )
    {
        var trainingCenter = await trainingCenterRepository.FindByConditionAsync(
            x => x.FkLinkedAccountId == request.LinkedAccountId,
            cancellationToken
        );

        return ApiResponse<ReadTrainingCenterModel>.Success(mapper.Map<ReadTrainingCenterModel>(trainingCenter));
    }
}
