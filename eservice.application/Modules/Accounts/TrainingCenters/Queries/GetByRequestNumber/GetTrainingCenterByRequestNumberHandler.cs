using AutoMapper;
using core.Models.Accounts.TrainingCenters.ReadModels;
using Core.SharedModels.Response;
using infra.Repository.Modules.Accounts.TrainingCenters;
using MediatR;

namespace services.Modules.Accounts.TrainingCenters.Queries.GetByRequestNumber;

internal sealed class GetTrainingCenterByRequestNumberHandler(
    ITrainingCenterRepository trainingCenterRepository,
    IMapper mapper
) : IRequestHandler<GetTrainingCenterByRequestNumberQuery, ApiResponse<ReadTrainingCenterModel>>
{
    public async Task<ApiResponse<ReadTrainingCenterModel>> Handle(
        GetTrainingCenterByRequestNumberQuery request,
        CancellationToken cancellationToken
    )
    {
        var trainingCenter = await trainingCenterRepository.GetByRequestNumberAsync(
            request.RequestNumber,
            cancellationToken
        );

        return ApiResponse<ReadTrainingCenterModel>.Success(mapper.Map<ReadTrainingCenterModel>(trainingCenter));
    }
}
