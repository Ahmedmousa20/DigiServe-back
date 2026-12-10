using AutoMapper;
using core.Models.services.Exhibition;
using core.Models.Services.Exhibition.Informatives;
using core.Models.Services.Exhibition.Informatives.Modification;
using core.Models.Services.Exhibition.Modification;
using infra.Repository.Modules.Services.ApplicantDrafts;
using MediatR;
using Newtonsoft.Json;

namespace services.Modules.services.Exhbition.Informatives.New.Queries.GetDraft;

public class GetInformativeModificationDraftHandler
    : IRequestHandler<GetInformativeModificationDraftQuery, InformativeModificationConcatedModel>
{
    private readonly IApplicantDraftRepository _draftRepository;
    private readonly IMapper _mapper;

    public GetInformativeModificationDraftHandler(IApplicantDraftRepository draftRepository, IMapper mapper)
    {
        _draftRepository = draftRepository;
        _mapper = mapper;
    }

    public async Task<InformativeModificationConcatedModel> Handle(
        GetInformativeModificationDraftQuery request,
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
        var flat = JsonConvert.DeserializeObject<FlatInformativeDraft>(draft.JsonValue);

        return new InformativeModificationConcatedModel
        {
            //CommercialModification = _mapper.Map<CommercialModificationModel>(flat),
            InformativeModifyReason = flat.ReasonModification ?? new ExhibitionReasonModificationModel(),
            Declaration = flat.Declaration ?? new ExhibitionDeclarationModel(),
        };
    }
}
