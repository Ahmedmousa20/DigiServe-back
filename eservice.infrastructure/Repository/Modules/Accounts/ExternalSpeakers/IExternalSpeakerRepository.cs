using Infrastructure.Interfaces;

namespace infra.Repository.Modules.Accounts.ExternalSpeakers;

public interface IExternalSpeakerRepository : IGenericRepository<ExternalSpeaker>
{
    Task<ExternalSpeaker> GetByRequestNumberAsync(string requestNumber, CancellationToken cancellationToken = default);
}
