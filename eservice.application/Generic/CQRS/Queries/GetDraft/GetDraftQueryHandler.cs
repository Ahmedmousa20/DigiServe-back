using core.Extensions;
using infra.Repository.Modules.Services.ApplicantDrafts;
using MediatR;

namespace services.Generic.CQRS.Queries.GetDraft;

public class GetDraftQueryHandler<TModel> : IRequestHandler<GetDraftQuery<TModel>, TModel>
{
    private readonly IApplicantDraftRepository _draftRepository;

    public GetDraftQueryHandler(IApplicantDraftRepository draftRepository)
    {
        _draftRepository = draftRepository;
    }

    public async Task<TModel> Handle(GetDraftQuery<TModel> request, CancellationToken cancellationToken)
    {
        var draft = await _draftRepository.FindByConditionAsync(
            x => x.RequestNumber == request.RequestNumber,
            cancellationToken
        );
        if (draft == null)
            throw new Exception($"Draft not found for requestNumber {request.RequestNumber}");

        var model = draft.JsonValue.Deserialize<TModel>();
        return model;
    }
}
