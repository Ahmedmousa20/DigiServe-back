using AutoMapper;
using core.Models.Accounts.Speakers.ReadModels;
using infra.Repository.Modules.Accounts.Speakers;
using infra.UserContext;
using MediatR;

namespace services.Modules.Accounts.Speakers.Queries.GetByLinkedAccount;

internal sealed class GetByLinkedAccountHandler(
    ISpeakerRepository speakerRepository,
    IUserContext userContext,
    IMapper mapper
) : IRequestHandler<GetByLinkedAccountQuery, ReadSpeakerModel>
{
    public async Task<ReadSpeakerModel> Handle(GetByLinkedAccountQuery request, CancellationToken cancellationToken)
    {
        var speaker = await speakerRepository.GetByLinkedAccountIdAsync(
            userContext.LinkedAccountId.Value,
            cancellationToken
        );
        return mapper.Map<ReadSpeakerModel>(speaker);
    }
}
