using AutoMapper;
using core.Entities.Setting;
using Infrastructure.Interfaces;
using MediatR;

namespace services.Modules.Setting.SubEnumValues.Queries.List;

internal sealed class ListSubEnumValueHandler(IGenericRepository<SubEnumValue> subEnumValueRepository, IMapper mapper)
    : IRequestHandler<ListSubEnumValueQuery, IEnumerable<SubEnumValue>>
{
    public async Task<IEnumerable<SubEnumValue>> Handle(
        ListSubEnumValueQuery request,
        CancellationToken cancellationToken
    )
    {
        IEnumerable<SubEnumValue>? subEnumValues = new List<SubEnumValue>();

        if (request.FkEnumValueId.HasValue)
        {
            subEnumValues = await subEnumValueRepository.FindByConditionAsync(x =>
                x.FkEnumValueId == request.FkEnumValueId
            );
        }
        else
        {
            subEnumValues = await subEnumValueRepository.GetAllAsync();
        }

        return mapper.Map<IEnumerable<SubEnumValue>>(subEnumValues);
    }
}
