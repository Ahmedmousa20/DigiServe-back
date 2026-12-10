using AutoMapper;
using core.Models.Services.Exhibition.Consumptives.New;
using core.Models.Services.Summit.AccompanyingConsumptives.Modification;
using infra.Repository.Modules.Services.ApplicantDrafts;
using MediatR;
using Newtonsoft.Json;

namespace services.Modules.services.Summits.AccompanyingConsumptives.New.Queries.GetDraft;

public class GetAccompanyingConsumptiveModificationDraftHandler
    : IRequestHandler<
        GetAccompanyingConsumptiveModificationDraftQuery,
        AccompanyingConsumptiveModificationConcatedModel
    >
{
    private readonly IApplicantDraftRepository _draftRepository;
    private readonly IMapper _mapper;

    public GetAccompanyingConsumptiveModificationDraftHandler(IApplicantDraftRepository draftRepository, IMapper mapper)
    {
        _draftRepository = draftRepository;
        _mapper = mapper;
    }

    public async Task<AccompanyingConsumptiveModificationConcatedModel> Handle(
        GetAccompanyingConsumptiveModificationDraftQuery request,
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
        var flat = JsonConvert.DeserializeObject<FlatConsumptiveDraft>(draft.JsonValue);

        return new AccompanyingConsumptiveModificationConcatedModel
        {
            //ConsumptiveModification = _mapper.Map<ConsumptiveModificationModel>(flat),
            //AccompanyingConsumptiveModifyReason = flat.ReasonModification ?? new SummitReasonModificationModel(),
            //Declaration = flat.Declaration ?? new SummitDeclarationModel(),
        };
    }
}
