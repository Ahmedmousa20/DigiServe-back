using AutoMapper;
using core.Models.Accounts.ProfessionalScientificHealthAssociations.ReadModels;
using Core.SharedModels.Response;
using infra.Repository.Modules.Accounts.ProfessionalScientificHealthAssociations;
using Core.Exceptions;
using Infrastructure.Interfaces;
using MediatR;
using Services.Error;
using static core.Enum.Enum;
using LinkedAccountEntity = core.Entities.Accounts.LinkedAccount;

namespace services.Modules.Accounts.ProfessionalScientificHealthAssociations.Commands.Update;

internal sealed class UpdateProfessionalScientificHealthAssociationHandler(
    IProfessionalScientificHealthAssociationRepository professionalScientificHealthAssociationRepository,
    IGenericRepository<LinkedAccountEntity> linkedAccountRepository,
    IUnitOfWork unitOfWork,
    IMapper mapper
)
    : IRequestHandler<
        UpdateProfessionalScientificHealthAssociationCommand,
        ApiResponse<ReadProfessionalScientificHealthAssociationModel>
    >
{
    public async Task<ApiResponse<ReadProfessionalScientificHealthAssociationModel>> Handle(
        UpdateProfessionalScientificHealthAssociationCommand request,
        CancellationToken cancellationToken
    )
    {
        var linkedAccount =
            await linkedAccountRepository.GetByIdAsync(request.LinkedAccountId, cancellationToken)
            ?? throw new BusinessValidationException(ErrorMessages.LINKED_ACCOUNT_NOT_FOUND);

        if (linkedAccount.StatusId != (int)ApplicationStatusEnum.PendingCompletionOfRequirements)
            throw new BusinessValidationException(ErrorMessages.CAN_NOT_UDPATE_RQEUEST);

        var professionalScientificHealthAssociation =
            await professionalScientificHealthAssociationRepository.FindByConditionAsync(
                x => x.FkLinkedAccountId == request.LinkedAccountId,
                cancellationToken
            );

        mapper.Map(request.Model.RegistrationDataModel, professionalScientificHealthAssociation);
        mapper.Map(request.Model.LocationDataModel, professionalScientificHealthAssociation);
        mapper.Map(request.Model.AcceptanceDataModel, professionalScientificHealthAssociation);
        mapper.Map(request.Model.AccountDataModel, professionalScientificHealthAssociation);
        professionalScientificHealthAssociation.Email = request.Model.VerifyDataModel.Email;

        linkedAccount.StatusId = (int)LinkedAccountStatus.WaitingForLinked;
        professionalScientificHealthAssociationRepository.Update(professionalScientificHealthAssociation);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var model = mapper.Map<ReadProfessionalScientificHealthAssociationModel>(
            professionalScientificHealthAssociation
        );
        return new() { Data = model };
    }
}
