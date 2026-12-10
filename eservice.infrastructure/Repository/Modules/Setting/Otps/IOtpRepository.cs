using System.Linq.Expressions;
using core.Entities.Setting;
using Infrastructure.Interfaces;

namespace infra.Repository.Modules.Setting.Otps;

public interface IOtpRepository : IGenericRepository<Otp>
{
    Task CleanUpOtpsAsync(DateTime cutoff, CancellationToken cancellationToken = default);

    Task<Otp> GetLastOtpOtpForCheckIntervalAsyc(
        Expression<Func<Otp, bool>> filter,
        CancellationToken cancellationToken = default
    );
}
