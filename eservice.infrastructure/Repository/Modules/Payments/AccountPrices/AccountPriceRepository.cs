using core.Entities.Payments;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;

namespace infra.Repository.Modules.Payments.AccountPrices;

public sealed class AccountPriceRepository : GenericRepository<AccountPrice>, IAccountPriceRepository
{
    public AccountPriceRepository(ApplicationDBContext context)
        : base(context) { }
}
