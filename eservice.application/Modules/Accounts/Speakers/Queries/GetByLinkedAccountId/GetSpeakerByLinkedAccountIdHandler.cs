using AutoMapper;
using core.Models.Accounts.Speakers.ReadModels;
using Core.SharedModels.Response;
using infra.Repository.Modules.Accounts.Speakers;
using MediatR;

namespace services.Modules.Accounts.Speakers.Queries.GetByLinkedAccountId;

internal sealed class GetSpeakerByLinkedAccountIdHandler(ISpeakerRepository speakerRepository, IMapper mapper)
    : IRequestHandler<GetSpeakerByLinkedAccountIdQuery, ApiResponse<ReadSpeakerModel>>
{
    public async Task<ApiResponse<ReadSpeakerModel>> Handle(
        GetSpeakerByLinkedAccountIdQuery request,
        CancellationToken cancellationToken
    )
    {
        var speaker = await speakerRepository.GetByLinkedAccountIdAsync(request.LinkedAccountId, cancellationToken);
        var speakerModel = mapper.Map<ReadSpeakerModel>(speaker);
        return new() { Data = speakerModel };
    }
}
