using AutoMapper;
using core.Entities.Setting;
using core.Models.Setting;
using Infrastructure.Interfaces;
using MediatR;

namespace services.Modules.Setting.Queries.GetMailTemplate;

internal sealed class GetMailTemplateHandler(
    IGenericRepository<MailTemplateParameter> mailTemplateParameterRepositiory,
    IMapper mapper
) : IRequestHandler<GetMailTemplateParameterQuery, IEnumerable<MailTemplateParameterModel>>
{
    public async Task<IEnumerable<MailTemplateParameterModel>> Handle(
        GetMailTemplateParameterQuery request,
        CancellationToken cancellationToken
    )
    {
        var parameters = await mailTemplateParameterRepositiory.FindByConditionAsync(p =>
            p.MessageTypeId == request.MessageTypeId
        );
        var model = mapper.Map<IEnumerable<MailTemplateParameterModel>>(parameters);
        return model;
    }
}
