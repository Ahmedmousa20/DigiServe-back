using AutoMapper;
using core.Models.EconomicClassification;
using MediatR;

namespace services.Modules.EconomicClassification.Query;

public class GetCategoryByGroupIdHandler(ICategoryRepository groupRepo, IMapper mapper)
    : IRequestHandler<GetCategoryByGroupIdQuery, IEnumerable<CategoryModel>>
{


    public async Task<IEnumerable<CategoryModel>> Handle(GetCategoryByGroupIdQuery request, CancellationToken cancellationToken)
    {

        var data = await groupRepo.GetCategoryByGroupId(request.GroupId, cancellationToken);
        var dto = mapper.Map<IEnumerable<CategoryModel>>(data);
        return dto;
    }
}
