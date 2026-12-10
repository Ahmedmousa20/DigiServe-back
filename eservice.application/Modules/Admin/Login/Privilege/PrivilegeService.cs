using AutoMapper;
using Core.Entities.Auth;
using core.FilterParamsModels.Login;
using Core.Models.Login;
using Infrastructure.Interfaces;
using Services.Generic;

namespace services.Modules.Admin.Login;

public class PrivilegeService(IGenericRepository<Privilege> repository, IMapper mapper)
    : GenericService<
        Privilege,
        PrivilegeModel,
        IGenericRepository<Privilege>,
        PrivilegeFilterParams
    >(repository, mapper),
        IPrivilegeService { }
