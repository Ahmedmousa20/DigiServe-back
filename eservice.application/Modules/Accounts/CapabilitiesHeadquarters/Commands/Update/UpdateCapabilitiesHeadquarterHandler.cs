using AutoMapper;
using core.Models.Accounts.CapabilitiesHeadquarters.ReadModels;
using Core.SharedModels.Response;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters;
using Core.Exceptions;
using eservice.integration.SaudiMinistryCommerce.Service;
using Infrastructure.Interfaces;
using MediatR;
using Services.Error;
using static core.Enum.Enum;
using LinkedAccountEntity = core.Entities.Accounts.LinkedAccount;

namespace services.Modules.Accounts.CapabilitiesHeadquarters.Commands.Update;

internal sealed class UpdateCapabilitiesHeadquarterHandler(
    ICapabilitiesHeadquarterRepository capabilitiesHeadquarterRepository,
    IGenericRepository<LinkedAccountEntity> linkedAccountRepository,
    IUnitOfWork unitOfWork,
    IMapper mapper,
    ISaudiMinistryCommerceService saudiMinistryCommerceService
) : IRequestHandler<UpdateCapabilitiesHeadquarterCommand, ApiResponse<ReadCapabilitiesHeadquarterModel>>
{
    public async Task<ApiResponse<ReadCapabilitiesHeadquarterModel>> Handle(
        UpdateCapabilitiesHeadquarterCommand request,
        CancellationToken cancellationToken
    )
    {
        var linkedAccount =
            await linkedAccountRepository.GetByIdAsync(request.LinkedAccountId, cancellationToken)
            ?? throw new BusinessValidationException(ErrorMessages.LINKED_ACCOUNT_NOT_FOUND);

        if (linkedAccount.StatusId != (int)ApplicationStatusEnum.PendingCompletionOfRequirements)
            throw new BusinessValidationException(ErrorMessages.CAN_NOT_UDPATE_RQEUEST);

        await CapabilitiesHeadquarterActivityRules.EnsureExhibitionCentersActivityAsync(
            saudiMinistryCommerceService,
            request.Model?.RegistrationDataModel,
            cancellationToken
        );

        var capabilitiesHeadquarter = await capabilitiesHeadquarterRepository.FindByConditionAsync(
            x => x.FkLinkedAccountId == request.LinkedAccountId,
            cancellationToken
        );

        mapper.Map(request.Model.RegistrationDataModel, capabilitiesHeadquarter);
        mapper.Map(request.Model.LocationDataModel, capabilitiesHeadquarter);
        mapper.Map(request.Model.AcceptanceDataModel, capabilitiesHeadquarter);
        mapper.Map(request.Model.AccountDataModel, capabilitiesHeadquarter);
        mapper.Map(request.Model.HallsDataModel, capabilitiesHeadquarter);
        capabilitiesHeadquarter.Email = request.Model.VerifyDataModel.Email;

        linkedAccount.StatusId = (int)LinkedAccountStatus.WaitingForLinked;
        capabilitiesHeadquarterRepository.Update(capabilitiesHeadquarter);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var model = mapper.Map<ReadCapabilitiesHeadquarterModel>(capabilitiesHeadquarter);
        return new() { Data = model };
    }
}
