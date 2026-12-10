using core.Entities.Accounts.Speakers;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

namespace infra.Repository.Modules.Accounts.Speakers;

public sealed class SpeakerRepository : GenericRepository<Speaker>, ISpeakerRepository
{
    public SpeakerRepository(ApplicationDBContext context)
        : base(context) { }

    public Task<Speaker> GetByLinkedAccountIdAsync(int linkedAccountId, CancellationToken cancellationToken = default)
    {
        return context
            .Speakers.AsNoTracking()
            .Where(x => x.FkLinkedAccountId == linkedAccountId)
            .Include(x => x.SpeakerEvents)
            .ThenInclude(x => x.Category)
            .Include(x => x.SpeakerEvents)
            .ThenInclude(x => x.EconomicSection)
            .Include(x => x.SpeakerEvents)
            .ThenInclude(x => x.ClassificationGroup)
            .Include(x => x.SpeakerEvents)
            .ThenInclude(x => x.Service)
            .Include(x => x.SpeakerEvents)
            .ThenInclude(x => x.Country)
            .Include(x => x.LinkedAccount)
            .ThenInclude(x => x.EntityType)
            .Include(x => x.LinkedAccount)
            .ThenInclude(x => x.Status)
            .Include(x => x.Nationality)
            .Include(x => x.EducationLevel)
            .Include(x => x.Gender)
            .Include(x => x.Region)
            .Include(x => x.ResidenceCountry)
            .Include(x => x.City)
            .FirstAsync(cancellationToken);
    }

    public Task<Speaker> GetByRequestNumberAsync(string requestNumber, CancellationToken cancellationToken = default)
    {
        return context
            .Speakers.AsNoTracking()
            .Where(x => x.LinkedAccount.RequestNumber == requestNumber)
            .Include(x => x.SpeakerEvents)
            .ThenInclude(x => x.Category)
            .Include(x => x.SpeakerEvents)
            .ThenInclude(x => x.EconomicSection)
            .Include(x => x.SpeakerEvents)
            .ThenInclude(x => x.ClassificationGroup)
            .Include(x => x.SpeakerEvents)
            .ThenInclude(x => x.Service)
            .Include(x => x.SpeakerEvents)
            .ThenInclude(x => x.Country)
            .Include(x => x.LinkedAccount)
            .ThenInclude(x => x.EntityType)
            .Include(x => x.LinkedAccount)
            .ThenInclude(x => x.Status)
            .Include(x => x.Nationality)
            .Include(x => x.EducationLevel)
            .Include(x => x.Gender)
            .Include(x => x.Region)
            .Include(x => x.ResidenceCountry)
            .Include(x => x.City)
            .FirstAsync(cancellationToken);
    }
}
