using Core.Entities.Auth;
using core.FilterParamsModels.Login;
using Core.Models.Login;
using Infrastructure.Interfaces;
using Services.Generic;

namespace services.Modules.Admin.Login;

public interface IPrivilegeService
    : IGenericService<
        Privilege,
        PrivilegeModel,
        IGenericRepository<Privilege>,
        PrivilegeFilterParams
    > { }
