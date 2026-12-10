using AutoMapper;
using core.Models.Accounts.Speakers.ReadModels;
using infra.Repository.Modules.Accounts.Speakers;
using MediatR;

namespace services.Modules.Accounts.Speakers.Queries.GetBySSN;

internal sealed class GetSpeakerBySSNHandler(ISpeakerRepository speakerRepository, IMapper mapper)
    : IRequestHandler<GetSpeakerBySSNQuery, ReadSpeakerModel>
{
    public async Task<ReadSpeakerModel> Handle(GetSpeakerBySSNQuery request, CancellationToken cancellationToken)
    {
        var phoneWithoutPlus = request.Phone?.TrimStart('+');
        var phoneWithPlus = "+" + phoneWithoutPlus;

        var speaker = await speakerRepository.FindByConditionAsync(
            x => (x.Phone == phoneWithoutPlus || x.Phone == phoneWithPlus)
                 && x.SSN == request.SSN,
            cancellationToken
        );

        return mapper.Map<ReadSpeakerModel>(speaker);
    }
}
