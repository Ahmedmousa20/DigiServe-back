using core.Entities.Payments;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
using static core.Enum.Enum;

namespace infra.Repository.Modules.Payments.ServicePrices;

public sealed class ServicePriceRepository : GenericRepository<ServicePrice>, IServicePriceRepository
{
    public ServicePriceRepository(ApplicationDBContext context)
        : base(context) { }

    public Task<ServicePrice> GetByServiceTypeAsync(
        ServiceType serviceType,
        bool isLocalPrice,
        CancellationToken cancellationToken = default
    ) =>
        context.ServicePrices.FirstOrDefaultAsync(
            x => x.FkServiceId == (int)serviceType && (x.Local != null && x.Local == isLocalPrice),
            cancellationToken
        );
}
