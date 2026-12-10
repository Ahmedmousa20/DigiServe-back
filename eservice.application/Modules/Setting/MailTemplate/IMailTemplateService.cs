using Core.Entities.Setting;
using core.FilterParamsModels.Setting;
using core.Models.Setting;
using Infrastructure.Interfaces;
using Services.Generic;

namespace services;

public interface IMailTemplateService
    : IGenericService<
        MailTemplate,
        MailTemplateModel,
        IGenericRepository<MailTemplate>,
        MailTemplateFilterParam
    >
{
    Task<IEnumerable<MailTemplateParameterModel>> GetMailTemplateParametersByMessageTypeId(
        int MessageTypeId
    );
}
