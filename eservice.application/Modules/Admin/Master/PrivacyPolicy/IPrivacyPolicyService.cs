using core.Entities.Master;
using core.FilterParamsModels.Master;
using Core.Models.Admin.Master;
using Infrastructure.Interfaces;
using Services.Generic;

namespace Services.Admin.Master;

public interface IPrivacyPolicyService
    : IGenericService<
        PrivacyPolicy,
        PrivacyPolicyModel,
        IGenericRepository<PrivacyPolicy>,
        PrivacyPolicyFilterParams
    > { }
