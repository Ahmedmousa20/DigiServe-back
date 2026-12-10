using AutoMapper;
using core.Models.EconomicClassification;
using infra.Repository.Modules.EconomicClassification.Group;
using MediatR;

namespace services.Modules.EconomicClassification.Query;

public class GetGroupingBySectionIdHandler(IGroupRepository groupRepo, IMapper mapper)
    : IRequestHandler<GetGroupBySectionIdQuery, IEnumerable<ClassificationGroupModel>>
{
    public async Task<IEnumerable<ClassificationGroupModel>> Handle(
        GetGroupBySectionIdQuery request,
        CancellationToken cancellationToken
    )
    {
        var data = await groupRepo.GetGroupBySectionId(request.SectionId, cancellationToken);
        var dto = mapper.Map<IEnumerable<ClassificationGroupModel>>(data);
        return dto;
    }
}
