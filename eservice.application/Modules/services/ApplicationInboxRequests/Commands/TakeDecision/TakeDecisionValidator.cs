using core.Models.services;
using FluentValidation;
using infra.Repository.Modules.Services.ApplicantDrafts;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.UserContext;
using integration.Service;
using Services.Error;
using services.Modules.services.Validations;

namespace services.Modules.services.ApplicationInboxRequests.Commands.TakeDecision;

public sealed class TakeDecisionValidator : AbstractValidator<TakeDecisionCommand>
{
    public TakeDecisionValidator(
        IApplicationInboxRequestRepository applicationInboxRequestRepository,
        IApplicantDraftRepository applicantDraftRepository,
        IWorkflowService workflowService,
        IUserContext userContext
    )
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => new RequestNumberRequestModel(x.Model.RequestNumber))
            .SetValidator(x => new RequestNumberValidator(applicationInboxRequestRepository));

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    var processINstanceId =
                        await applicationInboxRequestRepository.GetProcessInstanceByRequestNumberAsync(
                            req.Model.RequestNumber,
                            ct
                        );
                    return await workflowService.GuranteeUserAssigneeAsync(
                        processINstanceId,
                        userContext.UserId.Value,
                        ct
                    );
                }
            )
            .WithMessage(ErrorMessages.YOU_NOT_ASSIGN_FOR_THIS_REQUEST);
    }
}
