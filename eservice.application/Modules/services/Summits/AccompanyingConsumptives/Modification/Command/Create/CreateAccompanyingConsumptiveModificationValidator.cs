using FluentValidation;
using infra.Repository.Modules.Orders;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.UserContext;
using services.Modules.Accounts.LinkedAccounts.Queries.GetActiveLinkedAccount;
using services.Modules.services.ApplicationInboxRequests.Queries.GuaranteeRequestApplicationByRequestNumber;
using static core.Enum.Enum;

namespace services.Modules.services.Summits.AccompanyingConsumptives.Modification.Command.Create;

public class CreateAccompanyingConsumptiveModificationValidator
    : AbstractValidator<CreateAccompanyingConsumptiveModificationCommand>
{
    public CreateAccompanyingConsumptiveModificationValidator(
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
                x.concatedModel.RequestNumber,
                ApplicationProcessType.Modification
            ))
            .SetValidator(new GuaranteeRequestApplicationByRequestNumberValidator(applicationInboxRequestRepository));
    }
}
