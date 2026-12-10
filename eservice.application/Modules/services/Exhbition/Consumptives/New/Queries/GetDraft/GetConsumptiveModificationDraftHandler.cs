using AutoMapper;
using core.Models.services.Exhibition;
using core.Models.Services.Exhibition.Consumptives.Modification;
using core.Models.Services.Exhibition.Consumptives.New;
using core.Models.Services.Exhibition.Modification;
using infra.Repository.Modules.Services.ApplicantDrafts;
using MediatR;
using Newtonsoft.Json;

namespace services.Modules.services.Exhbition.Consumptives.New.Queries.GetDraft;

public class GetConsumptiveModificationDraftHandler
    : IRequestHandler<GetConsumptiveModificationDraftQuery, ConsumptiveModificationConcatedModel>
{
    private readonly IApplicantDraftRepository _draftRepository;
    private readonly IMapper _mapper;

    public GetConsumptiveModificationDraftHandler(IApplicantDraftRepository draftRepository, IMapper mapper)
    {
        _draftRepository = draftRepository;
        _mapper = mapper;
    }

    public async Task<ConsumptiveModificationConcatedModel> Handle(
        GetConsumptiveModificationDraftQuery request,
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

        return new ConsumptiveModificationConcatedModel
        {
            //ConsumptiveModification = _mapper.Map<ConsumptiveModificationModel>(flat),
            ConsumptiveModifyReason = flat.ReasonModification ?? new ExhibitionReasonModificationModel(),
            Declaration = flat.Declaration ?? new ExhibitionDeclarationModel(),
        };
    }
}
