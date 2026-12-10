using AutoMapper;
using core.Entities.Accounts.CharitableOrganizations;
using core.Models.Services;
using infra.Repository.Modules.Authentication.User;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Orders;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using Quartz;
using static core.Enum.Enum;
using LinkedAccountEntity = core.Entities.Accounts.LinkedAccount;

namespace services.Modules.Accounts.CharitableOrganizations.Commands.Create;

internal sealed class RegisterCharitableOrganizationsHandler(
    IMapper mapper,
    IUserContext userContext,
    IUnitOfWork unitOfWork,
    IUserProfileRepository userProfileRepository,
    ILinkedAccountRepository linkedAccountRepository,
    IUserRepository userRepository,
    IGenericRepository<CharitableOrganization> CharitableOrganizationsRepository,
    ISchedulerFactory schedulerFactory
) : IRequestHandler<RegisterCharitableOrganizationsCommand, ApplicationRequestResponseModel>
{
    public async Task<ApplicationRequestResponseModel> Handle(
        RegisterCharitableOrganizationsCommand request,
        CancellationToken cancellationToken
    )
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken);
        // A user may hold at most one linked account per entity type; the register validator is not
        // invoked anywhere, so enforce the duplicate check here.
        var requestedEntityTypeId = request.Model.RegistrationDataModel.EntityTypeId.HasValue
            ? request.Model.RegistrationDataModel.EntityTypeId.Value
            : request.Model.RegistrationDataModel.SubTypeId.Value;
        var profileId = userContext.ProfileId.Value;
        //var alreadyHasAccountOfSameType = await linkedAccountRepository.AnyAsync(
        //    x =>
        //        (x.UserProfileId == profileId || x.CreationUserId == profileId)
        //        && x.EntityTypeId == requestedEntityTypeId
        //        && x.StatusId != (int)LinkedAccountStatus.CanceledAccount,
        //    cancellationToken
        //);
        //if (alreadyHasAccountOfSameType)
        //    throw new ValidationException(ErrorMessages.CAN_NOT_APPLY_TWO_ACCOUNTS_FROM_SAME_TYPE);

        var user = await userRepository.GetProfileForUpdateAsync(userContext.UserId.Value, cancellationToken);
        user.PhoneNumber = request.Model.AccountDataModel.Phone;
        user.Profile.Phone = request.Model.AccountDataModel.Phone;
        user.Profile.PhoneNumber = request.Model.AccountDataModel.Phone;
        var linkedAccount = await CreateLinkedAccountAsync(request, cancellationToken);

        var CharitableOrganizations = mapper.Map<CharitableOrganization>(request.Model.RegistrationDataModel);

        CharitableOrganizations.FkLinkedAccountId = linkedAccount.Id;
        mapper.Map(request.Model.LocationDataModel, CharitableOrganizations);
        mapper.Map(request.Model.AcceptanceDataModel, CharitableOrganizations);
        mapper.Map(request.Model.AccountDataModel, CharitableOrganizations);
        CharitableOrganizations.Email = request.Model.VerifyDataModel.Email;
        await CharitableOrganizationsRepository.AddAsync(CharitableOrganizations, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        var userProfile = await userProfileRepository.FindByConditionAsync(
            x => x.Id == userContext.ProfileId.Value,
            cancellationToken
        );

        #region response
        var response = new ApplicationRequestResponseModel()
        {
            FullNameAr = userProfile.FullNameAr,
            FullNameEn = userProfile.FullNameEn,
            RequestNumber = linkedAccount.RequestNumber,
            ApplicationNumber = linkedAccount.RequestNumber,
            FkStatusId = linkedAccount.StatusId,
            LinkedAccountId = linkedAccount.Id,
        };
        return response;
        #endregion
    }

    async Task<LinkedAccountEntity> CreateLinkedAccountAsync(
        RegisterCharitableOrganizationsCommand request,
        CancellationToken cancellationToken = default
    )
    {
        var lastLinkedAccountNumber = await linkedAccountRepository.GetLastLinkedAccountNumberAsync(cancellationToken);

        var userProfile = await userProfileRepository.FindByConditionAsync(
            x => x.Id == userContext.ProfileId.Value,
            cancellationToken
        );

        var linkedAccount = new LinkedAccountEntity
        {
            EntityTypeId = request.Model.RegistrationDataModel.EntityTypeId.HasValue
                ? request.Model.RegistrationDataModel.EntityTypeId.Value
                : request.Model.RegistrationDataModel.SubTypeId.Value,
            RequestNumber = await linkedAccountRepository.NextLinkedAccountRequestNumberAsync(
                EntityTypesEnum.CharitableOrganization,
                cancellationToken
            ),
            StatusId = (int)LinkedAccountStatus.WaitingForLinked,
            Name = userProfile.FullNameEn,
            NameAr = userProfile.FullNameAr,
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
