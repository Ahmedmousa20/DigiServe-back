using AutoMapper;
using core.Models.Accounts.Speakers.ReadModels;
using Core.SharedModels.Response;
using infra.Repository.Modules.Accounts.Speakers;
using Core.Exceptions;
using Infrastructure.Interfaces;
using MediatR;
using Services.Error;
using static core.Enum.Enum;
using LinkedAccountEntity = core.Entities.Accounts.LinkedAccount;

namespace services.Modules.Accounts.Speakers.Commands.Update;

internal sealed class UpdateSpeakerHandler(
    ISpeakerRepository speakerRepository,
    IGenericRepository<LinkedAccountEntity> linkedAccountRepository,
    IUnitOfWork unitOfWork,
    IMapper mapper
) : IRequestHandler<UpdateSpeakerCommand, ApiResponse<ReadSpeakerModel>>
{
    public async Task<ApiResponse<ReadSpeakerModel>> Handle(
        UpdateSpeakerCommand request,
        CancellationToken cancellationToken
    )
    {
        var linkedAccount =
            await linkedAccountRepository.GetByIdAsync(request.LinkedAccountId, cancellationToken)
            ?? throw new BusinessValidationException(ErrorMessages.LINKED_ACCOUNT_NOT_FOUND);

        if (linkedAccount.StatusId != (int)ApplicationStatusEnum.PendingCompletionOfRequirements)
            throw new BusinessValidationException(ErrorMessages.CAN_NOT_UDPATE_RQEUEST);

        var speaker = await speakerRepository.FindByConditionAsync(
            x => x.FkLinkedAccountId == request.LinkedAccountId,
            cancellationToken
        );

        var speakerId = speaker.Id;
        var fkLinkedAccountId = speaker.FkLinkedAccountId;

        mapper.Map(request.Model, speaker);

        // Preserve EF keys: the write model carries its own Id which must not overwrite the tracked entity's key.
        speaker.Id = speakerId;
        speaker.FkLinkedAccountId = fkLinkedAccountId;

        linkedAccount.StatusId = (int)LinkedAccountStatus.WaitingForLinked;
        speakerRepository.Update(speaker);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new() { Data = mapper.Map<ReadSpeakerModel>(speaker) };
    }
}
