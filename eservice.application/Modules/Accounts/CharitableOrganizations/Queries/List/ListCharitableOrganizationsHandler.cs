using core.Models.Accounts.CharitableOrganizations.ReadModels;
using infra.Repository.Modules.Accounts.CharitableOrganizations;
using MediatR;

namespace services.Modules.Accounts.CharitableOrganizations.Queries.List;

internal sealed class ListCharitableOrganizationsHandler(
    ICharitableOrganizationsRepository charitableOrganizationsRepository
)
    : IRequestHandler<
        ListCharitableOrganizationsQuery,
        IEnumerable<ListCharitableOrganizationsModel>
    >
{
    public async Task<IEnumerable<ListCharitableOrganizationsModel>> Handle(
        ListCharitableOrganizationsQuery request,
        CancellationToken cancellationToken
    )
    {
        // TODO: need to appy pagination for large data sets | need leader decision | written by: Ahmed Adel Bashas

        // var totalCount = await ProfessionalScientificHealthAssociationRepository.CountAsync(cancellationToken: cancellationToken);
        return await charitableOrganizationsRepository.ListAsync(
            request.PagingAndSortingParams,
            request.charitableOrganizationsFilterParams,
            cancellationToken
        );
    }
}
