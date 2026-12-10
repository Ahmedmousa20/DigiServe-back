using core.Entities.Master;
using core.FilterParamsModels.Master;
using Core.Models.Admin.Master;
using Infrastructure.Interfaces;
using Services.Generic;

namespace Services.Admin.Master;

public interface IAboutUsService
    : IGenericService<AboutUs, AboutUsModel, IGenericRepository<AboutUs>, AboutUsFilterParams>
{
    Task<List<AboutUsModel>> GetActiveAboutUs(bool? IsActive);
}
