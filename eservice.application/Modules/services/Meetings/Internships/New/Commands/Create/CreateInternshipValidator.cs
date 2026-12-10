using core.Entities.EconomicClassification;
using core.Entities.Lookup;
using core.Entities.Services;
using core.Extensions;
using core.Models.services;
using core.Models.Services;
using FluentValidation;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters.Halls;
using infra.Repository.Modules.Admin.Master.Service;
using infra.Repository.Modules.Lookup.Look_Up;
using infra.Repository.Modules.Orders;
using infra.Repository.Modules.Services.ApplicantDrafts;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.EventManagers;
using infra.UserContext;
using Infrastructure.Interfaces;
using Services.Error;
using services.Modules.Accounts.LinkedAccounts.Queries.GetActiveLinkedAccount;
using services.Modules.services.Meetings.Validations.New;
using services.Modules.services.Validations;

namespace services.Modules.services.Meetings.Internships.New.Commands.Create;

public sealed class CreateInternshipValidator : AbstractValidator<CreateInternshipCommand>
{
    public CreateInternshipValidator(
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
        IGenericRepository<ServiceAttachment> serviceAttachmentRepository,
        IApplicantDraftRepository applicantDraftRepository,
        IUserContext userContext,
        ILinkedAccountRepository linkedAccountRepository
    )
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => new GetActiveLinkedAccountQuery(userContext.LinkedAccountId.Value))
            .SetValidator(x => new GetActiveLinkedAccountValidator(linkedAccountRepository));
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
            .SetValidator(x => new RequestNumberValidator(applicationInboxRequestRepository))
            .When(x => x.Model.RequestNumber.HasValue());

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await lookupRepository.AnyAsync(
                        x => x.Id == req.Model.MeetingRequestCategoryAndAddressModel.FkInternshipTypeId,
                        ct
                    );
                }
            )
            .WithMessage(ErrorMessages.INTERNSHIP_TYPE_ID_NOT_EXIST);

        RuleFor(x => new DraftRequestNumberRequestModel(x.Model.RequestNumber))
            .SetValidator(x => new DraftRequestNumberValidator(applicantDraftRepository))
            .When(x => x.Model.RequestNumber.HasValue());

        //RuleFor(x => new ServiceAttachmentModel(x.Model.SupportedAttachmentUrls))
        //    .SetValidator(x => new ServiceAttachmentValidator(serviceAttachmentRepository))
        //    .OverridePropertyName(nameof(CreateWorkshopModel.SupportedAttachmentUrls));
    }
}
