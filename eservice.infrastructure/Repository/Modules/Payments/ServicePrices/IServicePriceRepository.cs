using core.Entities.Payments;
using Infrastructure.Interfaces;
using static core.Enum.Enum;

namespace infra.Repository.Modules.Payments.ServicePrices;

public interface IServicePriceRepository : IGenericRepository<ServicePrice>
{
    Task<ServicePrice> GetByServiceTypeAsync(
        ServiceType serviceType,
        bool isLocalPrice,
        CancellationToken cancellationToken = default
    );
}
