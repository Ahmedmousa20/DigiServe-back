using core.Entities.Auth;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;

namespace infra.Repository.Modules.Authentication.NafathCredentials;

public sealed class NafathCredentialRepository : GenericRepository<NafathCredential>, INafathCredentialRepository
{
    public NafathCredentialRepository(ApplicationDBContext context)
        : base(context) { }
}
