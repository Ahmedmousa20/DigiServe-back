using AutoMapper;
using core.Entities.Master;
using Core.FilterParamsModels.Master;
using Core.Models.Admin.Master;
using Infrastructure.Interfaces;
using Services.Generic;

namespace Service.Admin.Master;

public class SubscribeService(IGenericRepository<Subscribe> repository, IMapper mapper)
    : GenericService<
        Subscribe,
        SubscribeModel,
        IGenericRepository<Subscribe>,
        SubscribeFilterParams
    >(repository, mapper),
        ISubscribeService
{
    public async Task<List<SubscribeModel>> GetActiveSubscribers()
    {
        var Subscribers = await repository.FindByConditionAsync(ms => ms.IsActive);
        var SubscribersModels = mapper.Map<List<SubscribeModel>>(Subscribers);
        return SubscribersModels;
    }
}
