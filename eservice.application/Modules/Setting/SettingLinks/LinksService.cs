using AutoMapper;
using core.Entities.Setting.Links;
using core.FilterParamsModels.Setting;
using core.Models.Setting;
using Infrastructure.Interfaces;
using Services.Generic;

namespace services.Modules.Setting.SettingLinks;

public class LinksService(IGenericRepository<SocialMediaLinks> repository, IMapper mapper)
    : GenericService<
        SocialMediaLinks,
        LinksModel,
        IGenericRepository<SocialMediaLinks>,
        LinksFilterParam
    >(repository, mapper),
        ILinksService { }
