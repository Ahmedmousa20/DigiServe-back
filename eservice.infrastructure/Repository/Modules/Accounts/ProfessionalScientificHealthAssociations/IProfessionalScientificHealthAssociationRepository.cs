using core.Entities.Accounts.ProfessionalScientificHealthAssociations;
using Core.FilterParamsModels;
using core.Models.Accounts.ProfessionalScientificHealthAssociations.ReadModels;
using Infrastructure.Interfaces;

namespace infra.Repository.Modules.Accounts.ProfessionalScientificHealthAssociations;

public interface IProfessionalScientificHealthAssociationRepository
    : IGenericRepository<ProfessionalScientificHealthAssociation>
{
    Task<IReadOnlyCollection<ListProfessionalScientificHealthAssociationsModel>> ListAsync(
        PagingAndSortingParams pagingAndSortingParams,
        BaseFilterParams ProfessionalScientificHealthAssociationFilterParams,
        CancellationToken cancellationToken = default
    );

    Task<ProfessionalScientificHealthAssociation> GetByLinkedAccountIdAsync(
        int linkedAccountId,
        CancellationToken cancellationToken = default
    );

    Task<ProfessionalScientificHealthAssociation> GetByRequestNumberAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    );
}
