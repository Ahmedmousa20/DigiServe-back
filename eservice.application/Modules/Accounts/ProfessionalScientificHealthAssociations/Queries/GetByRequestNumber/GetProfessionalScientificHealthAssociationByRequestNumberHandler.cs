using AutoMapper;
using core.Entities.Payments;
using core.Models.Accounts.ProfessionalScientificHealthAssociations.ReadModels;
using core.Models.Payments;
using Core.SharedModels.Response;
using infra.Repository.Modules.Accounts.ProfessionalScientificHealthAssociations;
using Infrastructure.Interfaces;
using MediatR;

namespace services.Modules.Accounts.ProfessionalScientificHealthAssociations.Queries.GetByRequestNumber;

internal sealed class GetProfessionalScientificHealthAssociationByRequestNumberHandler(
    IProfessionalScientificHealthAssociationRepository professionalScientificHealthAssociationRepository,
    IGenericRepository<Invoice> invoiceRepository,
    IMapper mapper
)
    : IRequestHandler<
        GetProfessionalScientificHealthAssociationByRequestNumberQuery,
        ApiResponse<ReadProfessionalScientificHealthAssociationModel>
    >
{
    public async Task<ApiResponse<ReadProfessionalScientificHealthAssociationModel>> Handle(
        GetProfessionalScientificHealthAssociationByRequestNumberQuery request,
        CancellationToken cancellationToken
    )
    {
        var professionalScientificHealthAssociation =
            await professionalScientificHealthAssociationRepository.GetByRequestNumberAsync(
                request.RequestNumber,
                cancellationToken
            );

        var invoice = (
            await invoiceRepository.FindByConditionAsync(i =>
                i.FKRequestId == professionalScientificHealthAssociation.LinkedAccount.RequestId
            )
        )
            .OrderByDescending(x => x.CreationDate)
            .FirstOrDefault();

        var model = mapper.Map<ReadProfessionalScientificHealthAssociationModel>(
            professionalScientificHealthAssociation
        );

        model.LinkedAccount.Invoice = mapper.Map<InvoiceModel>(invoice);

        return new() { Data = model };
    }
}
