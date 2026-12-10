using AutoMapper;
using core.Models.Services.Exhibition.Commercials;
using core.Models.Services.Summit.Seminars.Modification;
using infra.Repository.Modules.Services.ApplicantDrafts;
using MediatR;
using Newtonsoft.Json;

namespace services.Modules.services.Summits.Seminars.New.Queries.GetDraft;

public class GetSeminarModificationDraftHandler
    : IRequestHandler<GetSeminarModificationDraftQuery, SeminarModificationConcatedModel>
{
    private readonly IApplicantDraftRepository _draftRepository;
    private readonly IMapper _mapper;

    public GetSeminarModificationDraftHandler(IApplicantDraftRepository draftRepository, IMapper mapper)
    {
        _draftRepository = draftRepository;
        _mapper = mapper;
    }

    public async Task<SeminarModificationConcatedModel> Handle(
        GetSeminarModificationDraftQuery request,
        CancellationToken cancellationToken
    )
    {
        // 1) Get draft record
        var draft = await _draftRepository.FindByConditionAsync(
            x => x.RequestNumber == request.RequestNumber,
            cancellationToken
        );

        if (draft == null)
            throw new Exception("Draft not found.");

        // 2) Deserialize JSON
        var flat = JsonConvert.DeserializeObject<FlatCommercialDraft>(draft.JsonValue);

        return new SeminarModificationConcatedModel
        {
            //CommercialModification = _mapper.Map<CommercialModificationModel>(flat),
            //SeminarModifyReason = flat.ReasonModification ?? new SummitReasonModificationModel(),
            //Declaration = flat.Declaration ?? new SummitDeclarationModel(),
        };
    }
}
