using AutoMapper;
using core.Models.Accounts.TrainingCenters.ReadModels;
using Core.SharedModels.Response;
using infra.Repository.Modules.Accounts.TrainingCenters;
using Core.Exceptions;
using Infrastructure.Interfaces;
using MediatR;
using Services.Error;
using static core.Enum.Enum;
using LinkedAccountEntity = core.Entities.Accounts.LinkedAccount;

namespace services.Modules.Accounts.TrainingCenters.Commands.Update;

internal sealed class UpdateTrainingCenterHandler(
    ITrainingCenterRepository trainingCenterRepository,
    IGenericRepository<LinkedAccountEntity> linkedAccountRepository,
    IUnitOfWork unitOfWork,
    IMapper mapper
) : IRequestHandler<UpdateTrainingCenterCommand, ApiResponse<ReadTrainingCenterModel>>
{
    public async Task<ApiResponse<ReadTrainingCenterModel>> Handle(
        UpdateTrainingCenterCommand request,
        CancellationToken cancellationToken
    )
    {
        var linkedAccount =
            await linkedAccountRepository.GetByIdAsync(request.LinkedAccountId, cancellationToken)
            ?? throw new BusinessValidationException(ErrorMessages.LINKED_ACCOUNT_NOT_FOUND);

        if (linkedAccount.StatusId != (int)ApplicationStatusEnum.PendingCompletionOfRequirements)
            throw new BusinessValidationException(ErrorMessages.CAN_NOT_UDPATE_RQEUEST);

        var trainingCenter = await trainingCenterRepository.FindByConditionAsync(
            x => x.FkLinkedAccountId == request.LinkedAccountId,
            cancellationToken
        );

        mapper.Map(request.Model, trainingCenter);

        linkedAccount.StatusId = (int)LinkedAccountStatus.WaitingForLinked;
        trainingCenterRepository.Update(trainingCenter);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return ApiResponse<ReadTrainingCenterModel>.Success(mapper.Map<ReadTrainingCenterModel>(trainingCenter));
    }
}
