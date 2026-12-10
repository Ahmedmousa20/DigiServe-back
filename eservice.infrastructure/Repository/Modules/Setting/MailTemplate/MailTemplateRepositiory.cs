using Core.Entities.Setting;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

namespace infra.Repository.Modules.Setting;

public sealed class MailTemplateRepositiory
    : GenericRepository<MailTemplate>,
        IMailTemplateRepositiory
{
    public MailTemplateRepositiory(ApplicationDBContext context)
        : base(context) { }

    public async Task<MailTemplate> GetByTypeAsync(
        int typeValue,
        CancellationToken cancellationToken = default
    ) =>
        await context
            .Set<MailTemplate>()
            .FirstAsync(x => x.FkMessageTypeId == typeValue, cancellationToken);
}
