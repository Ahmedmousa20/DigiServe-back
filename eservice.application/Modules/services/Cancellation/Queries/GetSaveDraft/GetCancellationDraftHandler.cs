using AutoMapper;
using core.Models.Services.Cancellation.WriteModels;
using infra.Repository.Modules.Services.ApplicantDrafts;
using MediatR;
using Newtonsoft.Json;

namespace services.Modules.services.Cancellation.Queries.GetSaveDraft;
public class GetCancellationDraftHandler
    : IRequestHandler<GetCancellationDraftQuery, CreateCancellationModel>
{
    private readonly IApplicantDraftRepository _draftRepository;
    private readonly IMapper _mapper;

    public GetCancellationDraftHandler(IApplicantDraftRepository draftRepository, IMapper mapper)
    {
        _draftRepository = draftRepository;
        _mapper = mapper;
    }

    public async Task<CreateCancellationModel> Handle(
       GetCancellationDraftQuery request,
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
        var flat = JsonConvert.DeserializeObject<CreateCancellationModel>(draft.JsonValue);



        return flat;
    }

}
