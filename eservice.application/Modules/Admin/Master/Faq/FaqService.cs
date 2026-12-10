using AutoMapper;
using core.Entities.Master;
using core.FilterParamsModels.Master;
using Core.Models.Admin.Master;
using Infrastructure.Interfaces;
using Services.Generic;

namespace Services.Admin.Master;

public class FaqService(IGenericRepository<Faq> repository, IMapper mapper)
    : GenericService<Faq, FaqModel, IGenericRepository<Faq>, FaqFilterParams>(repository, mapper),
        IFaqService
{
    public async Task<List<FaqModel>> GetActiveFaq(bool? IsActive)
    {
        var FaqService = (await repository.FindByConditionAsync(p => p.IsActive));
        var mainServiceModels = mapper.Map<List<FaqModel>>(FaqService);
        return mainServiceModels;
    }
}
