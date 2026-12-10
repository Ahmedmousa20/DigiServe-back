using AutoMapper;
using core.Entities.Accounts.Governmentals;
using core.Models.Accounts.Governmentals;
using Core.SharedModels.Response;
using FluentValidation;
using infra.Repository.Modules.Accounts.Governmentals;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Orders;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using Quartz;
using Services.Error;
using static core.Enum.Enum;
using LinkedAccountEntity = core.Entities.Accounts.LinkedAccount;

namespace services.Modules.Accounts.Governmentals.Commands.Register;

internal sealed class RegisterGovernmentalHandler(
    IGovernmentalRepository governmentalRepository,
    IUnitOfWork unitOfWork,
    IMapper mapper,
    ILinkedAccountRepository linkedAccountRepository,
    IUserContext userContext,
    IUserProfileRepository userProfileRepository,
    ISchedulerFactory schedulerFactory
) : IRequestHandler<RegisterGovernmentalCommand, ApiResponse<ReadGovernmentalModel>>
{
    public async Task<ApiResponse<ReadGovernmentalModel>> Handle(
        RegisterGovernmentalCommand request,
        CancellationToken cancellationToken
    )
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken);
        // A user may hold at most one linked account per entity type; the register validator is not
        // invoked anywhere, so enforce the duplicate check here.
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

        var governmental = mapper.Map<Governmental>(request.Model);
        var linkedAccount = await CreateLinkedAccountAsync(request, cancellationToken);
        governmental.FkLinkedAccountId = linkedAccount.Id;
        await governmentalRepository.AddAsync(governmental, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return new() { Data = mapper.Map<ReadGovernmentalModel>(governmental) };
    }

    async Task<LinkedAccountEntity> CreateLinkedAccountAsync(
        RegisterGovernmentalCommand request,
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
            EntityTypeId = request.Model.EntityTypeId.HasValue
                ? request.Model.EntityTypeId.Value
                : request.Model.SubTypeId.Value,
            RequestNumber = await linkedAccountRepository.NextLinkedAccountRequestNumberAsync(
                EntityTypesEnum.GovernmentalOrganization,
                cancellationToken
            ),
            StatusId = (int)LinkedAccountStatus.WaitingForLinked,
            Name = userProfile.FullNameEn,
            NameAr = userProfile.FullNameEn,
            Email = request.Model.Email,
            PhoneNumber = userProfile.PhoneNumber,// request.Model.Phone,
            IsPhoneNumberVerified = false,
            Number = ++lastLinkedAccountNumber,
            RequestId = Guid.NewGuid().ToString(),
            UserProfileId = userContext.ProfileId.Value,
        };

        await linkedAccountRepository.AddAsync(linkedAccount, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return linkedAccount;
    }
}
