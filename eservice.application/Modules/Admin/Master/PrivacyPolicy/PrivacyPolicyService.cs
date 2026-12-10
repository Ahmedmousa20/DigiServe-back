using AutoMapper;
using core.Entities.Master;
using core.FilterParamsModels.Master;
using Core.Models.Admin.Master;
using Infrastructure.Interfaces;
using Services.Generic;

namespace Services.Admin.Master;

public class PrivacyPolicyService(
    IGenericRepository<PrivacyPolicy> repository,
    IMapper mapper,
    IServiceProvider ServerProvider
)
    : GenericService<
        PrivacyPolicy,
        PrivacyPolicyModel,
        IGenericRepository<PrivacyPolicy>,
        PrivacyPolicyFilterParams
    >(repository, mapper),
        IPrivacyPolicyService { }
