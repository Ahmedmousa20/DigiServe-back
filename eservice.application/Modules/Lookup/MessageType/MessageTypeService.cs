using AutoMapper;
using Core.Entities.Admin.Lookup;
using core.FilterParamsModels.Lookup;
using Core.Models.Admin.Lookup;
using Infrastructure.Interfaces;
using Services.Generic;

namespace Services.Admin.Lookup;

public class MessageTypeService(IGenericRepository<MessageType> repository, IMapper mapper)
    : GenericService<
        MessageType,
        MessageTypeModel,
        IGenericRepository<MessageType>,
        MessageTypeFilterParams
    >(repository, mapper),
        IMessageTypeService
{
    public async Task<IEnumerable<MessageTypeModel>> GetActiveMessgaeTypes()
    {
        var data = (await repository.FindByConditionAsync(m => m.IsActive)).ToList();
        var dto = mapper.Map<IEnumerable<MessageTypeModel>>(data);
        return dto;
    }
}
