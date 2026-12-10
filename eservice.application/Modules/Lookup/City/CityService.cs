using AutoMapper;
using Core.Entities.Admin.Lookup;
using core.FilterParamsModels.Lookup;
using Core.Models.Admin.Lookup;
using Infrastructure.Interfaces;
using Services.Generic;

namespace Services.Admin.Lookup;

public class CityService(IGenericRepository<City> repository, IMapper mapper)
    : GenericService<City, CityModel, IGenericRepository<City>, CityFilterParams>(
        repository,
        mapper
    ),
        ICityService { }
