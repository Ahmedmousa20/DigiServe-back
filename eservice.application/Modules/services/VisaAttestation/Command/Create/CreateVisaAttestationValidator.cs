using FluentValidation;
using infra.Repository.Modules.Orders;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.UserContext;
using Services.Error;
using services.Modules.Accounts.LinkedAccounts.Queries.GetActiveLinkedAccount;
using services.Modules.services.ApplicationInboxRequests.Queries.GuaranteeRequestApplicationByRequestNumber;
using static core.Enum.Enum;

namespace services.Modules.services.VisaAttestation.Command.Create;

public class CreateVisaAttestationValidator : AbstractValidator<CreateVisaAttestationCommand>
{
    public CreateVisaAttestationValidator(
        IApplicationInboxRequestRepository applicationInboxRequestRepository,
        IUserContext userContext,
        ILinkedAccountRepository linkedAccountRepository
    )
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => new GetActiveLinkedAccountQuery(userContext.LinkedAccountId.Value))
            .SetValidator(x => new GetActiveLinkedAccountValidator(linkedAccountRepository));

        RuleFor(x => new GuaranteeRequestApplicationByRequestNumberQuery(
                x.Model.VisaAttestationModel.ParentRequestNumber,
                ApplicationProcessType.VisaAttestation
            ))
            .SetValidator(new GuaranteeRequestApplicationByRequestNumberValidator(applicationInboxRequestRepository));

        RuleFor(x => x.Model.VisaAttestationModel)
            .NotNull()
            .WithName("Visa Attestation data")
            .WithMessage(ErrorMessages.RequiredInput);

        //RuleFor(x => x.Model.VisaAttestationGeneralDataModel)
        //    .SetValidator(x => new RequestVisaAttestationReasonValidator());

        //RuleFor(x => new RequestNumberRequestModel(x.Model.VisaAttestationGeneralDataModel.RequestNumber))
        //    .SetValidator(x => new RequestNumberValidator(applicationInboxRequestRepository))
        //    .When(x => x.Model.VisaAttestationGeneralDataModel.RequestNumber.HasValue());

        //RuleFor(x => new RequestNumberRequestModel(x.Model.VisaAttestationGeneralDataModel.ParentRequestNumber))
        //    .SetValidator(x => new RequestNumberValidator(applicationInboxRequestRepository));
    }
}
