using core.Models.Setting;
using MediatR;

namespace services.Modules.Setting.Queries.GetMailTemplate;

public sealed record GetMailTemplateParameterQuery(int MessageTypeId)
    : IRequest<IEnumerable<MailTemplateParameterModel>>;
 