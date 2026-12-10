using AutoMapper;
using Core.Entities.Admin.Lookup;
using core.FilterParamsModels.Lookup;
using Core.Models.Admin.Lookup;
using Infrastructure.Interfaces;
using Services.Generic;

namespace Services.Admin.Lookup;

public class EventTypeService(IGenericRepository<EventType> repository, IMapper mapper)
    : GenericService<
        EventType,
        EventTypeModel,
        IGenericRepository<EventType>,
        EventTypeFilterParams
    >(repository, mapper),
        IEventTypeService
{
    public async Task<IEnumerable<EventTypeModel>> GetActiveEventTypes()
    {
        var data = (await repository.FindByConditionAsync(m => m.IsActive)).ToList();
        var dto = mapper.Map<IEnumerable<EventTypeModel>>(data);
        return dto;
    }
}
