using System.Data;
using AutoMapper;
using core.Entities.Accounts.Comapanies;
using Core.Entities.Auth;
using Core.Models.Login;
using Core.SharedModels.Response;
using eservice.integration.SaudiMinistryCommerce.Models;
using eservice.integration.SaudiMinistryCommerce.Service;
using FluentValidation;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Orders;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using Quartz;
using Services.Error;
using services.Modules.Accounts.LinkedAccounts.Commands.Register;
using static core.Enum.Enum;

namespace services.Modules.Accounts.LinkedAccount.Commands.Register;

internal sealed class RegisterLinkedAccountHandler(
    ILinkedAccountRepository linkedAccountRepository,
    ISaudiMinistryCommerceService saudiMinistryCommerceService,
    IUserContext userContext,
    IUnitOfWork unitOfWork,
    IUserProfileRepository userProfileRepository,
    IMapper mapper,
    ISchedulerFactory schedulerFactory,
    IValidator<RegisterLinkedAccountCommand> validator
) : IRequestHandler<RegisterLinkedAccountCommand, UserProfileModel>
{
    public async Task<UserProfileModel> Handle(
        RegisterLinkedAccountCommand request,
        CancellationToken cancellationToken
    )
    {
        // TO BE REMOVED
        //var validationResult = await validator.ValidateAsync(request, cancellationToken);
        //if (!validationResult.IsValid)
        //{
        //    throw new FluentValidation.ValidationException(validationResult.Errors);
        //}
        // REMOVE ABOVE

        // A user may hold at most one linked account per entity type; reject duplicates here because
        // the full validator above is disabled and the pipeline ValidationBehavior is a no-op.
        var requestedEntityTypeId = request.Model.EntityTypeId.HasValue
            ? request.Model.EntityTypeId.Value
            : request.Model.SubTypeId.Value;
        var profileId = userContext.ProfileId.Value;
        var alreadyHasAccountOfSameType = await linkedAccountRepository.AnyAsync(
            x =>
                (x.UserProfileId == profileId || x.CreationUserId == profileId)
                && x.EntityTypeId == requestedEntityTypeId
                && x.StatusId != (int)LinkedAccountStatus.CanceledAccount,
            cancellationToken
        );
        if (alreadyHasAccountOfSameType)
            throw new ValidationException(ErrorMessages.CAN_NOT_APPLY_TWO_ACCOUNTS_FROM_SAME_TYPE);

        await using var transaction = await unitOfWork.BeginTransactionAsync(
            IsolationLevel.Snapshot,
            cancellationToken
        );
        var userProfile = await userProfileRepository.LoadLinkedAccountAsync(
            userContext.UserId.Value,
            cancellationToken
        );
        var response = await saudiMinistryCommerceService.FetchOrganizationInformationAsync(
            request.Model.UnionNumber,
            cancellationToken
        );

        var linkedAccount = await MapToLinkedAccountAsync(request, userProfile, response, cancellationToken);
        userProfile.LinkedAccounts.Add(linkedAccount);
        userProfile.Phone = request.Model.PhoneNumber;
        userProfile.PhoneNumber = request.Model.PhoneNumber;
        userProfile.User.PhoneNumber = request.Model.PhoneNumber;
        userProfile.IsIndividual = false;
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        #region cron job
        //await LinkedAccountApprovedJob.StartTrigger(schedulerFactory, new() { LinkedAccountId = linkedAccount.Id });
        #endregion

        return mapper.Map<UserProfileModel>(userProfile);
    }

    async Task<core.Entities.Accounts.LinkedAccount> MapToLinkedAccountAsync(
        RegisterLinkedAccountCommand request,
        UserProfile userProfile,
        ApiResponse<SaudiMinistryCommerceModel> response,
        CancellationToken cancellationToken
    )
    {
        var lastLinkedAccountNumber = await linkedAccountRepository.GetLastLinkedAccountNumberAsync(cancellationToken);
        var linkedAccount = new core.Entities.Accounts.LinkedAccount
        {
            EntityTypeId = request.Model.EntityTypeId.HasValue
                ? request.Model.EntityTypeId.Value
                : request.Model.SubTypeId.Value,
            StatusId = request.Model.StatusId,
            RequestNumber = await linkedAccountRepository.NextLinkedAccountRequestNumberAsync(
                EntityTypesEnum.Company,
                cancellationToken
            ),
            Email = userProfile.Email,
            PhoneNumber = request.Model.PhoneNumber,
            IsPhoneNumberVerified = false,
            Number = ++lastLinkedAccountNumber,
            RequestId = Guid.NewGuid().ToString(),
            Company = mapper.Map<Company>(response.Data.MapToLinkedAccountModel(userProfile.User)),
        };
        // Keep the integration names (mapped above) before the request model is applied over them.
        var integrationName = linkedAccount.Company.Name;
        var integrationNameAr = linkedAccount.Company.NameAr;
        linkedAccount.Company.IsEmailVerified = true;
        mapper.Map(request.Model, linkedAccount.Company);

        // Names come from the integration when available, otherwise from the incoming model.
        var name = string.IsNullOrWhiteSpace(integrationName) ? request.Model.Name : integrationName;
        var nameAr = string.IsNullOrWhiteSpace(integrationNameAr) ? request.Model.NameAr : integrationNameAr;

        linkedAccount.Name = name;
        linkedAccount.NameAr = nameAr;
        linkedAccount.Company.Name = name;
        linkedAccount.Company.NameAr = nameAr;
        return linkedAccount;
    }
}
