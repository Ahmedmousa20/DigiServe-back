using core.Entities.EconomicClassification;
using core.Entities.Lookup;
using core.Entities.Services;
using core.Models.services;
using FluentValidation;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters.Halls;
using infra.Repository.Modules.Admin.Master.Service;
using infra.Repository.Modules.Lookup.Look_Up;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.EventManagers;
using infra.Repository.Modules.Services.Meetings.Internships.New;
using Infrastructure.Interfaces;
using integration.Contracts;
using integration.Service;
using Services.Error;
using services.Modules.services.Meetings.Internships.New.Queries.GetById;
using services.Modules.services.Meetings.Validations.New;
using services.Modules.services.Meetings.Workshops.New.Queries.GetById;
using services.Modules.services.Validations;
using static core.Enum.Enum;

namespace services.Modules.services.Meetings.Internships.New.Commands.Update;

public sealed class UpdateInternshipValidator : AbstractValidator<UpdateInternshipCommand>
{
    public UpdateInternshipValidator(
        IHallRepository hallRepository,
        ILookupRepository lookupRepository,
        IGenericRepository<SubLookup> subLookupRepository,
        IGenericRepository<EconomicSection> economicSectionRepository,
        IGenericRepository<ClassificationGroup> classificationGroupRepository,
        IGenericRepository<Category> categoryRepository,
        IServiceRepository serviceRepository,
        IGenericRepository<LevelOfMediaCoverage> levelOfMmediaCoverageRepository,
        IEventManagerRepository eventManagerRepository,
        IApplicationInboxRequestRepository applicationInboxRequestRepository,
        IInternshipRepository internshipRepository,
        IWorkflowService workflowService
    )
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    var processInstanceId =
                        await applicationInboxRequestRepository.GetProcessInstanceByRequestNumberAsync(
                            req.Model.RequestNumber,
                            ct
                        );
                    return await workflowService.GuranteeMessageExistAsync(
                        new FireFlowableMessageContract()
                        {
                            MessageType = FlowableMessage.CitizenUpdated,
                            ProcessInstanceId = processInstanceId,
                        },
                        ct
                    );
                }
            )
            .WithMessage(ErrorMessages.CAN_NOT_UDPATE_RQEUEST);

        RuleFor(x => new GetWorkshopByIdQuery(x.Model.Id))
            .SetValidator(new GetInternshipByIdValidator(internshipRepository));
        RuleFor(x => x.Model.MeetingHostPlaceModel)
            .SetValidator(x => new MeetingHostPlaceModelValidator(
                hallRepository,
                lookupRepository,
                subLookupRepository
            ));
        RuleFor(x => x.Model.MeetingRequestApprovalModel).SetValidator(x => new MeetingRequestApprovalModelValidator());
        RuleFor(x => x.Model.MeetingRequestCategoryAndAddressModel)
            .SetValidator(x => new MeetingRequestCategoryAndAddressModelValidator(
                economicSectionRepository,
                classificationGroupRepository,
                categoryRepository,
                lookupRepository,
                serviceRepository,
                levelOfMmediaCoverageRepository
            ));
        RuleFor(x => x.Model.MeetingRequestDataModel).SetValidator(x => new MeetingRequestDataModelValidator());
        RuleFor(x => x.Model.MeetingRequestOwnerDataModel)
            .SetValidator(x => new MeetingRequestOwnerDataModelValidator(eventManagerRepository));

        RuleFor(x => new RequestNumberRequestModel(x.Model.RequestNumber))
            .SetValidator(x => new RequestNumberValidator(applicationInboxRequestRepository));

        this.RuleForApplicantNotesWhenPendingCompletionOfRequirements(
            x => x.Model.RequestNumber,
            x => x.Model.MeetingRequestApprovalModel?.ApplicantNotesOnRequest,
            applicationInboxRequestRepository
        );
    }
}
