using Core.Entities.Setting;
using Infrastructure.Interfaces;

namespace infra.Repository.Modules.Setting;

public interface IMailTemplateRepositiory : IGenericRepository<MailTemplate>
{
    Task<MailTemplate> GetByTypeAsync(int typeValue, CancellationToken cancellationToken = default);
}
