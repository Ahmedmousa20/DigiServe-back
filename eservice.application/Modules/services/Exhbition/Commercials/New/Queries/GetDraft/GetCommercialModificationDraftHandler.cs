using AutoMapper;
using core.Models.services.Exhibition;
using core.Models.Services.Exhibition.Commercials;
using core.Models.Services.Exhibition.Commercials.Modification;
using core.Models.Services.Exhibition.Modification;
using infra.Repository.Modules.Services.ApplicantDrafts;
using MediatR;
using Newtonsoft.Json;

namespace services.Modules.services.Exhbition.Commercials.New.Queries.GetDraft;

public class GetCommercialModificationDraftHandler
    : IRequestHandler<GetCommercialModificationDraftQuery, CommercialModificationConcatedModel>
{
    private readonly IApplicantDraftRepository _draftRepository;
    private readonly IMapper _mapper;

    public GetCommercialModificationDraftHandler(IApplicantDraftRepository draftRepository, IMapper mapper)
    {
        _draftRepository = draftRepository;
        _mapper = mapper;
    }

    public async Task<CommercialModificationConcatedModel> Handle(
        GetCommercialModificationDraftQuery request,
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

        return new CommercialModificationConcatedModel
        {
            //CommercialModification = _mapper.Map<CommercialModificationModel>(flat),
            CommercialModifyReason = flat.ReasonModification ?? new ExhibitionReasonModificationModel(),
            Declaration = flat.Declaration ?? new ExhibitionDeclarationModel(),
        };
    }
}
