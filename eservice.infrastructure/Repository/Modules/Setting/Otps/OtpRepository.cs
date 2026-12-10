using System.Linq.Expressions;
using core.Entities.Setting;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

namespace infra.Repository.Modules.Setting.Otps;

public sealed class OtpRepository : GenericRepository<Otp>, IOtpRepository
{
    public OtpRepository(ApplicationDBContext context)
        : base(context) { }

    public async Task CleanUpOtpsAsync(DateTime cutoff, CancellationToken cancellationToken = default)
    {
        var pageSize = 10_000;
        while (await context.Set<Otp>().AnyAsync(x => x.CreationDate.Date < cutoff.Date))
            await context
                .Set<Otp>()
                .Where(x => x.CreationDate < cutoff)
                .OrderBy(x => x.Id)
                .Take(pageSize)
                .ExecuteDeleteAsync(cancellationToken);
    }

    public Task<Otp> GetLastOtpOtpForCheckIntervalAsyc(
        Expression<Func<Otp, bool>> filter,
        CancellationToken cancellationToken = default
    ) => context.OTPs.AsNoTracking().OrderByDescending(x => x.Id).FirstOrDefaultAsync(filter, cancellationToken);
}
