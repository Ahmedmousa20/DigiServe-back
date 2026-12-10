using AutoMapper;
using core.Models.Accounts.Governmentals;
using Core.SharedModels.Response;
using infra.Repository.Modules.Accounts.Governmentals;
using Core.Exceptions;
using Infrastructure.Interfaces;
using MediatR;
using Services.Error;
using static core.Enum.Enum;
using LinkedAccountEntity = core.Entities.Accounts.LinkedAccount;

namespace services.Modules.Accounts.Governmentals.Commands.Update;

internal sealed class UpdateGovernmentalHandler(
    IGovernmentalRepository governmentalRepository,
    IGenericRepository<LinkedAccountEntity> linkedAccountRepository,
    IUnitOfWork unitOfWork,
    IMapper mapper
) : IRequestHandler<UpdateGovernmentalCommand, ApiResponse<ReadGovernmentalModel>>
{
    public async Task<ApiResponse<ReadGovernmentalModel>> Handle(
        UpdateGovernmentalCommand request,
        CancellationToken cancellationToken
    )
    {
        var linkedAccount =
            await linkedAccountRepository.GetByIdAsync(request.LinkedAccountId, cancellationToken)
            ?? throw new BusinessValidationException(ErrorMessages.LINKED_ACCOUNT_NOT_FOUND);

        if (linkedAccount.StatusId != (int)ApplicationStatusEnum.PendingCompletionOfRequirements)
            throw new BusinessValidationException(ErrorMessages.CAN_NOT_UDPATE_RQEUEST);

        var governmental = await governmentalRepository.FindByConditionAsync(
            x => x.FkLinkedAccountId == request.LinkedAccountId,
            cancellationToken
        );

        mapper.Map(request.Model, governmental);

        linkedAccount.StatusId = (int)LinkedAccountStatus.WaitingForLinked;
        governmentalRepository.Update(governmental);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new() { Data = mapper.Map<ReadGovernmentalModel>(governmental) };
    }
}
