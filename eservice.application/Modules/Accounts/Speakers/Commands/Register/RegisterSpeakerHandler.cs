using AutoMapper;
using core.Entities.Accounts.Speakers;
using core.Models.Accounts.Speakers.ReadModels;
using infra.Repository.Modules.Accounts.Speakers;
using infra.Repository.Modules.Orders;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using Quartz;
using static core.Enum.Enum;
using LinkedAccountEntity = core.Entities.Accounts.LinkedAccount;

namespace services.Modules.Accounts.Speakers.Commands.Register;

internal sealed class RegisterSpeakerHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    ISpeakerRepository speakerRepository,
    IUserContext userContext,
    ILinkedAccountRepository linkedAccountRepository,
    ISchedulerFactory schedulerFactory
) : IRequestHandler<RegisterSpeakerCommand, ReadSpeakerModel>
{
    public async Task<ReadSpeakerModel> Handle(RegisterSpeakerCommand request, CancellationToken cancellationToken)
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken);

        var linkedAccount = await CreateLinkedAccountAsync(request, cancellationToken);
        var entity = mapper.Map<Speaker>(request.Model);
        entity.FkLinkedAccountId = linkedAccount.Id;
        await speakerRepository.AddAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        var result = mapper.Map<ReadSpeakerModel>(entity);
        result.UserProfileId = userContext.ProfileId.Value;

        return result;
    }

    async Task<LinkedAccountEntity> CreateLinkedAccountAsync(
        RegisterSpeakerCommand request,
        CancellationToken cancellationToken = default
    )
    {
        var lastLinkedAccountNumber = await linkedAccountRepository.GetLastLinkedAccountNumberAsync(cancellationToken);
        var linkedAccount = new LinkedAccountEntity
        {
            EntityTypeId = request.Model.EntityTypeId.HasValue
                ? request.Model.EntityTypeId.Value
                : request.Model.SubTypeId.Value,
            RequestNumber = await linkedAccountRepository.NextLinkedAccountRequestNumberAsync(
                EntityTypesEnum.Speaker,
                cancellationToken
            ),
            StatusId = (int)LinkedAccountStatus.WaitingForLinked,
            Name = request.Model.FullNameEn,
            NameAr = request.Model.FullNameAr,
            Email = request.Model.Email,
            PhoneNumber = request.Model.Phone,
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
