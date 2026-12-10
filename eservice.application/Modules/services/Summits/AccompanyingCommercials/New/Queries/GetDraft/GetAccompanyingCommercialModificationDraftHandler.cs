using AutoMapper;
using core.Models.Services.Exhibition.Commercials;
using core.Models.Services.Summit.AccompanyingCommercials.Modification;
using infra.Repository.Modules.Services.ApplicantDrafts;
using MediatR;
using Newtonsoft.Json;

namespace services.Modules.services.Summits.AccompanyingCommercials.New.Queries.GetDraft;

public class GetAccompanyingCommercialModificationDraftHandler
    : IRequestHandler<GetAccompanyingCommercialModificationDraftQuery, AccompanyingCommercialModificationConcatedModel>
{
    private readonly IApplicantDraftRepository _draftRepository;
    private readonly IMapper _mapper;

    public GetAccompanyingCommercialModificationDraftHandler(IApplicantDraftRepository draftRepository, IMapper mapper)
    {
        _draftRepository = draftRepository;
        _mapper = mapper;
    }

    public async Task<AccompanyingCommercialModificationConcatedModel> Handle(
        GetAccompanyingCommercialModificationDraftQuery request,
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

        return new AccompanyingCommercialModificationConcatedModel
        {
            //CommercialModification = _mapper.Map<CommercialModificationModel>(flat),
            //AccompanyingCommercialModifyReason = flat.ReasonModification ?? new SummitReasonModificationModel(),
            //Declaration = flat.Declaration ?? new SummitDeclarationModel(),
        };
    }
}
