using core.Entities.Setting.Links;
using core.FilterParamsModels.Setting;
using core.Models.Setting;
using Infrastructure.Interfaces;
using Services.Generic;

namespace services.Modules.Setting.SettingLinks;

public interface ILinksService
    : IGenericService<
        SocialMediaLinks,
        LinksModel,
        IGenericRepository<SocialMediaLinks>,
        LinksFilterParam
    > { }
