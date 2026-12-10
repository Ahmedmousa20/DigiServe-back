using AutoMapper;
using core.Entities.Master;
using core.FilterParamsModels.Master;
using Core.Models.Admin.Master;
using Infrastructure.Interfaces;
using Services.Generic;

namespace Services.Admin.Master;

public class AboutUsService(IGenericRepository<AboutUs> repository, IMapper mapper)
    : GenericService<AboutUs, AboutUsModel, IGenericRepository<AboutUs>, AboutUsFilterParams>(
        repository,
        mapper
    ),
        IAboutUsService
{
    public async Task<List<AboutUsModel>> GetActiveAboutUs(bool? IsActive)
    {
        var AboutUs = await repository.FindByConditionAsync(ms => ms.IsActive == IsActive);
        var AboutUsModels = mapper.Map<List<AboutUsModel>>(AboutUs);
        return AboutUsModels;
    }
}
