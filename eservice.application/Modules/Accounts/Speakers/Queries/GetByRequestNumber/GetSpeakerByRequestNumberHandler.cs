using AutoMapper;
using core.Models.Accounts.Speakers.ReadModels;
using Core.SharedModels.Response;
using infra.Repository.Modules.Accounts.Speakers;
using MediatR;

namespace services.Modules.Accounts.Speakers.Queries.GetByRequestNumber;

internal sealed class GetSpeakerByRequestNumberHandler(ISpeakerRepository speakerRepository, IMapper mapper)
    : IRequestHandler<GetSpeakerByRequestNumberQuery, ApiResponse<ReadSpeakerModel>>
{
    public async Task<ApiResponse<ReadSpeakerModel>> Handle(
        GetSpeakerByRequestNumberQuery request,
        CancellationToken cancellationToken
    )
    {
        var speaker = await speakerRepository.GetByRequestNumberAsync(request.RequestNumber, cancellationToken);
        return new() { Data = mapper.Map<ReadSpeakerModel>(speaker) };
    }
}
