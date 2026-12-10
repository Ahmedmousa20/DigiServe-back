using core.Extensions;
using core.Models.services;
using FluentValidation;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters.Halls;
using infra.Repository.Modules.Admin.Master.Service;
using infra.Repository.Modules.Lookup.Look_Up;
using infra.Repository.Modules.Lookup.SubLookup;
using infra.Repository.Modules.Orders;
using infra.Repository.Modules.Services.ApplicantDrafts;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Meetings.Workshops.New;
using infra.UserContext;
using Infrastructure.Interfaces;
using services.Modules.Accounts.LinkedAccounts.Queries.GetActiveLinkedAccount;
using services.Modules.services.ApplicationInboxRequests.Queries.GuaranteeRequestApplicationByRequestNumber;
using services.Modules.services.Meetings.Validations.Modification;
using services.Modules.services.Meetings.Validations.New;
using services.Modules.services.Validations;
using static core.Enum.Enum;

namespace services.Modules.services.Meetings.Workshops.Modification.Commands.Create;

public class CreateWorkshopModificationValidator : AbstractValidator<CreateWorkshopModificationCommand>
{
    public CreateWorkshopModificationValidator(
        IHallRepository hallRepository,
        ILookupRepository lookupRepository,
        IServiceRepository serviceRepository,
        IApplicationInboxRequestRepository applicationInboxRequestRepository,
        IApplicantDraftRepository applicantDraftRepository,
        ISubLookupRepository subLookupRepository,
        IWorkshopRepository workshopRepository,
        IGenericRepository<Core.Entities.Admin.Setting.EnumValue> enumValueRepository,
        IUserContext userContext,
        ILinkedAccountRepository linkedAccountRepository
    )
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => new GetActiveLinkedAccountQuery(userContext.LinkedAccountId.Value))
            .SetValidator(x => new GetActiveLinkedAccountValidator(linkedAccountRepository));

        RuleFor(x => x)
            .CustomAsync(
                async (req, context, ct) =>
                {
                    var requestNumber = await workshopRepository.GetRequestNumberByIdAsync(req.Model.FKParentId, ct);

                    var query = new GuaranteeRequestApplicationByRequestNumberQuery(
                        requestNumber,
                        ApplicationProcessType.Modification
                    );

                    var queryValidator = new GuaranteeRequestApplicationByRequestNumberValidator(
                        applicationInboxRequestRepository
                    );

                    var result = await queryValidator.ValidateAsync(query, ct);

                    if (!result.IsValid)
                    {
                        foreach (var error in result.Errors)
                            context.AddFailure(error.PropertyName, error.ErrorMessage);
                    }
                }
            );
        RuleFor(x => x.Model.MeetingRequestModificationPlaceModel)
            .SetValidator(x => new MeetingRequestModificationPlaceValidator(
                lookupRepository,
                enumValueRepository,
                subLookupRepository
            ))
            .When(x => x.Model.MeetingModifyToggle.IsPlaceChanged);

        RuleFor(x => x.Model.MeetingRequestModificationDateModel)
            .SetValidator(x => new MeetingRequestModificationDateValidator())
            .When(x => x.Model.MeetingModifyToggle.IsDateChanged);

        RuleFor(x => x.Model.MeetingRequestModificationReasonModel)
            .SetValidator(x => new MeetingRequestModificationReasonValidator());

        RuleFor(x => x.Model.MeetingRequestApprovalModel).SetValidator(x => new MeetingRequestApprovalModelValidator());

        RuleFor(x => new RequestNumberRequestModel(x.Model.RequestNumber))
            .SetValidator(x => new RequestNumberValidator(applicationInboxRequestRepository))
            .When(x => x.Model.RequestNumber.HasValue());
    }
}
