using core.Entities.Master;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

namespace infra.Repository.Modules.Admin.Master;

public sealed class RateRepository : GenericRepository<Rate>, IRateRepository
{
    public RateRepository(ApplicationDBContext context)
        : base(context) { }

    public async Task<object> GetRateStatisticsAsync(
        DateTime? creationDate,
        CancellationToken cancellationToken = default
    )
    {
        var query = context.Set<Rate>().AsQueryable();
        if (creationDate.HasValue)
        {
            query = query.Where(r => r.CreationDate.Date == creationDate.Value.Date);
        }
        var stats = await query
            .GroupBy(r => 1)
            .Select(g => new
            {
                excellentRate = g.Count(r => r.RateNumber == 5),
                veryGood = g.Count(r => r.RateNumber == 4),
                good = g.Count(r => r.RateNumber == 3),
                intermediate = g.Count(r => r.RateNumber == 2),
                poor = g.Count(r => r.RateNumber == 1),
            })
            .FirstOrDefaultAsync();
        return stats
            ?? new
            {
                excellentRate = 0,
                veryGood = 0,
                good = 0,
                intermediate = 0,
                poor = 0,
            };
    }
}
