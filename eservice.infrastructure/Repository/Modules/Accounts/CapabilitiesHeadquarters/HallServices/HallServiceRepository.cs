using core.Entities.Accounts.CapabilitiesHeadquarters.Halls;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;

namespace infra.Repository.Modules.Accounts.CapabilitiesHeadquarters.HallServices;

public sealed class HallServiceRepository : GenericRepository<HallService>, IHallServiceRepository
{
    public HallServiceRepository(ApplicationDBContext context)
        : base(context) { }
}
