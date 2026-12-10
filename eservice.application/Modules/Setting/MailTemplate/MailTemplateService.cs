using AutoMapper;
using core.Entities.Setting;
using Core.Entities.Setting;
using core.FilterParamsModels.Setting;
using core.Models.Setting;
using Infrastructure.Interfaces;
using Services.Generic;

namespace services;

public class MailTemplateService(
    IGenericRepository<MailTemplate> repository,
    IGenericRepository<MailTemplateParameter> repository2,
    IMapper mapper
)
    : GenericService<
        MailTemplate,
        MailTemplateModel,
        IGenericRepository<MailTemplate>,
        MailTemplateFilterParam
    >(repository, mapper),
        IMailTemplateService
{
    public async Task<
        IEnumerable<MailTemplateParameterModel>
    > GetMailTemplateParametersByMessageTypeId(int MessageTypeId)
    {
        var Parameters = await (
            repository2.FindByConditionAsync(p => p.MessageTypeId == MessageTypeId)
        );
        var model = mapper.Map<IEnumerable<MailTemplateParameterModel>>(Parameters);
        return model;
    }
}
