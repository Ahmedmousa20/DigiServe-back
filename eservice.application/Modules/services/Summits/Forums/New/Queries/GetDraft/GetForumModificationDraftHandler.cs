using AutoMapper;
using core.Models.Services.Summit.Forums.Modification;
using infra.Repository.Modules.Services.ApplicantDrafts;
using MediatR;

namespace services.Modules.services.Summits.Forums.New.Queries.GetDraft;

public class GetForumModificationDraftHandler
    : IRequestHandler<GetForumModificationDraftQuery, ForumModificationConcatedModel>
{
    private readonly IApplicantDraftRepository _draftRepository;
    private readonly IMapper _mapper;

    public GetForumModificationDraftHandler(IApplicantDraftRepository draftRepository, IMapper mapper)
    {
        _draftRepository = draftRepository;
        _mapper = mapper;
    }

    public async Task<ForumModificationConcatedModel> Handle(
        GetForumModificationDraftQuery request,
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
        //var flat = JsonConvert.DeserializeObject<FlatCommercialDraft>(draft.JsonValue);

        return new ForumModificationConcatedModel
        {
            //ConferenceModification = _mapper.Map<ConferenceModificationModel>(flat),
            //ConferenceModifyReason = flat.ReasonModification ?? new ExhibitionReasonModificationModel(),
            //Declaration = flat.Declaration ?? new ExhibitionDeclarationModel(),
        };
    }
}
