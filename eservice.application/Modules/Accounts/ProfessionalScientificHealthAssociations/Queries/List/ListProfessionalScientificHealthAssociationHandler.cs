using core.Models.Accounts.ProfessionalScientificHealthAssociations.ReadModels;
using infra.Repository.Modules.Accounts.ProfessionalScientificHealthAssociations;
using MediatR;

namespace services.Modules.Accounts.ProfessionalScientificHealthAssociations.Queries.PaginateProfessionalScientificHealthAssociations;

internal sealed class ListProfessionalScientificHealthAssociationHandler(
    IProfessionalScientificHealthAssociationRepository ProfessionalScientificHealthAssociationRepository
)
    : IRequestHandler<
        ListProfessionalScientificHealthAssociationsQuery,
        IEnumerable<ListProfessionalScientificHealthAssociationsModel>
    >
{
    public async Task<IEnumerable<ListProfessionalScientificHealthAssociationsModel>> Handle(
        ListProfessionalScientificHealthAssociationsQuery request,
        CancellationToken cancellationToken
    )
    {
        // TODO: need to appy pagination for large data sets | need leader decision | written by: Ahmed Adel Bashas

        // var totalCount = await ProfessionalScientificHealthAssociationRepository.CountAsync(cancellationToken: cancellationToken);
        return await ProfessionalScientificHealthAssociationRepository.ListAsync(
            request.PagingAndSortingParams,
            request.ProfessionalScientificHealthAssociationFilterParams,
            cancellationToken
        );
    }
}
