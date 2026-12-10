using static core.Enum.Enum;

namespace infra.Repository.Modules.Services.ApplicationRequests;

/// <summary>
/// Issues unique application numbers (e.g. <c>MW2026-70001</c>) safely under concurrent requests.
/// </summary>
public interface IApplicationNumberService
{
    Task<string> NextAsync(
        ServiceType serviceType,
        ApplicationProcessType applicationProcessType,
        LocationCategory? locationCategory = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Gap-filling variant of <see cref="NextAsync"/> for prefixes whose numbers can be given back, e.g. a consumptive
    /// draft that switches between "CP" and "CT" frees the number it held. Issues the highest number of the prefix/year
    /// that is actually stored in the inbox + 1 (never below the configured first sequence), so a freed number at the
    /// tail of the sequence is reused instead of leaving a gap.
    /// <para>
    /// Must run inside the caller's open transaction on the same <c>ApplicationDBContext</c>: it holds the prefix/year
    /// lock until that transaction ends, which is what stops two requests receiving the same number. Call it as late as
    /// possible (right before the final save/commit) to keep the lock short. Every allocation of a prefix that uses this
    /// method must use it, never <see cref="NextAsync"/>.
    /// </para>
    /// </summary>
    Task<string> NextInTransactionAsync(
        ServiceType serviceType,
        ApplicationProcessType applicationProcessType,
        LocationCategory? locationCategory = null,
        CancellationToken cancellationToken = default
    );
}
