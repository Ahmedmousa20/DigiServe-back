using AutoMapper;
using Core.Entities.Admin.Lookup;
using core.FilterParamsModels.Lookup;
using Core.Models.Admin.Lookup;
using Infrastructure.Interfaces;
using Services.Generic;

namespace Services.Admin.Lookup;

public class RegionService(IGenericRepository<Region> repository, IMapper mapper)
    : GenericService<Region, RegionModel, IGenericRepository<Region>, RegionFilterParams>(
        repository,
        mapper
    ),
        IRegionService { }
