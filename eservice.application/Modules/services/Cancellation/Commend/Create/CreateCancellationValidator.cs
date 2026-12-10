using core.Extensions;
using core.Models.services;
using FluentValidation;
using infra.Repository.Modules.Orders;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.UserContext;
using Services.Error;
using services.Modules.Accounts.LinkedAccounts.Queries.GetActiveLinkedAccount;
using services.Modules.services.ApplicationInboxRequests.Queries.GuaranteeRequestApplicationByRequestNumber;
using services.Modules.services.Cancellation.Validations;
using services.Modules.services.Validations;
using static core.Enum.Enum;

namespace services.Modules.services.Cancellation.Commend.Create;

public class CreateCancellationValidator : AbstractValidator<CreateCancellationCommand>
{
    public CreateCancellationValidator(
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
                x.Model.CancellationGeneralDataModel.ParentRequestNumber,
                ApplicationProcessType.Cancellation
            ))
            .SetValidator(new GuaranteeRequestApplicationByRequestNumberValidator(applicationInboxRequestRepository));

        RuleFor(x => x.Model.CancellationGeneralDataModel)
            .NotNull()
            .WithMessage(ErrorMessages.CANCELLATIONREASON_ISREQUERED);

        RuleFor(x => x.Model.CancellationGeneralDataModel).SetValidator(x => new RequestCancellationReasonValidator());

        RuleFor(x => new RequestNumberRequestModel(x.Model.CancellationGeneralDataModel.RequestNumber))
            .SetValidator(x => new RequestNumberValidator(applicationInboxRequestRepository))
            .When(x => x.Model.CancellationGeneralDataModel.RequestNumber.HasValue());

        RuleFor(x => new RequestNumberRequestModel(x.Model.CancellationGeneralDataModel.ParentRequestNumber))
            .SetValidator(x => new RequestNumberValidator(applicationInboxRequestRepository));
    }
}
