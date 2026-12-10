using AutoMapper;
using core.Entities.Accounts.CapabilitiesHeadquarters;
using core.Models.Services;
using eservice.integration.SaudiMinistryCommerce.Service;
using infra.Repository.Modules.Authentication.User;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Orders;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using Quartz;
using static core.Enum.Enum;
using LinkedAccountEntity = core.Entities.Accounts.LinkedAccount;

namespace services.Modules.Accounts.CapabilitiesHeadquarters.Commands.Create;

internal sealed class RegisterCapabilitiesHeadquarterHandler(
    IMapper mapper,
    IUserContext userContext,
    IUnitOfWork unitOfWork,
    IUserProfileRepository userProfileRepository,
    ILinkedAccountRepository linkedAccountRepository,
    IUserRepository userRepository,
    IGenericRepository<CapabilitiesHeadquarter> capabilitiesHeadquarterRepository,
    ISchedulerFactory schedulerFactory,
    ISaudiMinistryCommerceService saudiMinistryCommerceService
) : IRequestHandler<RegisterCapabilitiesHeadquarterCommand, ApplicationRequestResponseModel>
{
    public async Task<ApplicationRequestResponseModel> Handle(
        RegisterCapabilitiesHeadquarterCommand request,
        CancellationToken cancellationToken
    )
    {
        // Checked here (not in a validator) because the MediatR ValidationBehavior is a no-op.
        // Runs before the transaction so the MoC call doesn't hold it open.
        await CapabilitiesHeadquarterActivityRules.EnsureExhibitionCentersActivityAsync(
            saudiMinistryCommerceService,
            request.Model?.RegistrationDataModel,
            cancellationToken
        );

        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken);
        var user = await userRepository.GetProfileForUpdateAsync(userContext.UserId.Value, cancellationToken);
        user.PhoneNumber = request.Model.AccountDataModel.Phone;
        user.Profile.Phone = request.Model.AccountDataModel.Phone;
        user.Profile.PhoneNumber = request.Model.AccountDataModel.Phone;
        var linkedAccount = await CreateLinkedAccountAsync(request, cancellationToken);

        var capabilitiesHeadquarter = mapper.Map<CapabilitiesHeadquarter>(request.Model.RegistrationDataModel);

        capabilitiesHeadquarter.FkLinkedAccountId = linkedAccount.Id;
        mapper.Map(request.Model.LocationDataModel, capabilitiesHeadquarter);
        mapper.Map(request.Model.AcceptanceDataModel, capabilitiesHeadquarter);
        mapper.Map(request.Model.AccountDataModel, capabilitiesHeadquarter);
        mapper.Map(request.Model.HallsDataModel, capabilitiesHeadquarter);
        capabilitiesHeadquarter.Email = request.Model.VerifyDataModel.Email;
        await capabilitiesHeadquarterRepository.AddAsync(capabilitiesHeadquarter, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        #region response
        var response = new ApplicationRequestResponseModel()
        {
            FullNameAr = capabilitiesHeadquarter.NameAr,
            FullNameEn = capabilitiesHeadquarter.NameEn,
            RequestNumber = linkedAccount.RequestNumber,
            ApplicationNumber = linkedAccount.RequestNumber,
            FkStatusId = linkedAccount.StatusId,
            LinkedAccountId = linkedAccount.Id,
        };
        return response;
        #endregion
    }

    async Task<LinkedAccountEntity> CreateLinkedAccountAsync(
        RegisterCapabilitiesHeadquarterCommand request,
        CancellationToken cancellationToken = default
    )
    {
        var lastLinkedAccountNumber = await linkedAccountRepository.GetLastLinkedAccountNumberAsync(cancellationToken);
        var linkedAccount = new LinkedAccountEntity
        {
            EntityTypeId = request.Model.RegistrationDataModel.EntityTypeId.HasValue
                ? request.Model.RegistrationDataModel.EntityTypeId.Value
                : request.Model.RegistrationDataModel.SubTypeId.Value,
            RequestNumber = await linkedAccountRepository.NextLinkedAccountRequestNumberAsync(
                EntityTypesEnum.CapabilitiesHeadquarter,
                cancellationToken
            ),
            StatusId = (int)LinkedAccountStatus.WaitingForLinked,
            Name = request.Model.RegistrationDataModel.NameEn,
            NameAr = request.Model.RegistrationDataModel.NameAr,
            Email = request.Model.VerifyDataModel.Email,
            PhoneNumber = request.Model.AccountDataModel.Phone,
            IsPhoneNumberVerified = true,
            Number = ++lastLinkedAccountNumber,
            RequestId = Guid.NewGuid().ToString(),
            UserProfileId = userContext.ProfileId.Value,
        };

        await linkedAccountRepository.AddAsync(linkedAccount, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return linkedAccount;
    }
}
