using AutoMapper;
using core.Entities.Payments;
using core.Models.Accounts.ProfessionalScientificHealthAssociations.ReadModels;
using core.Models.Payments;
using Core.SharedModels.Response;
using infra.Repository.Modules.Accounts.ProfessionalScientificHealthAssociations;
using Infrastructure.Interfaces;
using MediatR;
using services.Templates.AccountsTemplates.Service;

namespace services.Modules.Accounts.ProfessionalScientificHealthAssociations.Queries.GetByLinkedAccountId;

internal sealed class GetProfessionalScientificHealthAssociationByLinkedAccountIdHandler(
    IProfessionalScientificHealthAssociationRepository ProfessionalScientificHealthAssociationRepository,
    IGenericRepository<Invoice> invoiceRepository,
    IMapper mapper,
    IAccountsTemplatesService accountsTemplatesService
)
    : IRequestHandler<
        GetProfessionalScientificHealthAssociationByLinkedAccountIdQuery,
        ApiResponse<ReadProfessionalScientificHealthAssociationModel>
    >
{
    public async Task<ApiResponse<ReadProfessionalScientificHealthAssociationModel>> Handle(
        GetProfessionalScientificHealthAssociationByLinkedAccountIdQuery request,
        CancellationToken cancellationToken
    )
    {
        var ProfessionalScientificHealthAssociation =
            await ProfessionalScientificHealthAssociationRepository.GetByLinkedAccountIdAsync(
                request.LinkedAccountId,
                cancellationToken
            );

        var invoice = (
            await invoiceRepository.FindByConditionAsync(i =>
                i.FKRequestId == ProfessionalScientificHealthAssociation.LinkedAccount.RequestId
            )
        )
            .OrderByDescending(x => x.CreationDate)
            .FirstOrDefault();

        var model = mapper.Map<ReadProfessionalScientificHealthAssociationModel>(
            ProfessionalScientificHealthAssociation
        );

        model.LinkedAccount.Invoice = mapper.Map<InvoiceModel>(invoice);

        return new() { Data = model };
    }
}
