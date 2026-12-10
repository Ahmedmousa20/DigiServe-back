using AutoMapper;
using core.Models.Accounts.CharitableOrganizations.ReadModels;
using Core.SharedModels.Response;
using infra.Repository.Modules.Accounts.CharitableOrganizations;
using Core.Exceptions;
using Infrastructure.Interfaces;
using MediatR;
using Services.Error;
using static core.Enum.Enum;
using LinkedAccountEntity = core.Entities.Accounts.LinkedAccount;

namespace services.Modules.Accounts.CharitableOrganizations.Commands.Update;

internal sealed class UpdateCharitableOrganizationsHandler(
    ICharitableOrganizationsRepository charitableOrganizationsRepository,
    IGenericRepository<LinkedAccountEntity> linkedAccountRepository,
    IUnitOfWork unitOfWork,
    IMapper mapper
) : IRequestHandler<UpdateCharitableOrganizationsCommand, ApiResponse<ReadCharitableOrganizationsModel>>
{
    public async Task<ApiResponse<ReadCharitableOrganizationsModel>> Handle(
        UpdateCharitableOrganizationsCommand request,
        CancellationToken cancellationToken
    )
    {
        var linkedAccount =
            await linkedAccountRepository.GetByIdAsync(request.LinkedAccountId, cancellationToken)
            ?? throw new BusinessValidationException(ErrorMessages.LINKED_ACCOUNT_NOT_FOUND);

        if (linkedAccount.StatusId != (int)ApplicationStatusEnum.PendingCompletionOfRequirements)
            throw new BusinessValidationException(ErrorMessages.CAN_NOT_UDPATE_RQEUEST);

        var charitableOrganization = await charitableOrganizationsRepository.FindByConditionAsync(
            x => x.FkLinkedAccountId == request.LinkedAccountId,
            cancellationToken
        );

        mapper.Map(request.Model.RegistrationDataModel, charitableOrganization);
        mapper.Map(request.Model.LocationDataModel, charitableOrganization);
        mapper.Map(request.Model.AcceptanceDataModel, charitableOrganization);
        mapper.Map(request.Model.AccountDataModel, charitableOrganization);
        charitableOrganization.Email = request.Model.VerifyDataModel.Email;

        linkedAccount.StatusId = (int)LinkedAccountStatus.WaitingForLinked;
        charitableOrganizationsRepository.Update(charitableOrganization);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var model = mapper.Map<ReadCharitableOrganizationsModel>(charitableOrganization);
        return new() { Data = model };
    }
}
