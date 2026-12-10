using core.Entities.EconomicClassification;
using core.Entities.Lookup;
using core.Entities.Services;
using core.Extensions;
using core.Models.services;
using FluentValidation;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters.Halls;
using infra.Repository.Modules.Admin.Master.Service;
using infra.Repository.Modules.Lookup.Look_Up;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.EventManagers;
using Infrastructure.Interfaces;
using services.Modules.services.Meetings.Validations.New;
using services.Modules.services.Validations;

namespace services.Modules.services.Meetings.Lectures.New.Commands.Create;

public sealed class CreateLectureValidator : AbstractValidator<CreateLectureCommand>
{
    public CreateLectureValidator(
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
        IGenericRepository<ServiceAttachment> serviceAttachmentRepository
    )
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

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

        //RuleFor(x => new ServiceAttachmentModel(x.Model.SupportedAttachmentUrls))
        //    .SetValidator(x => new ServiceAttachmentValidator(serviceAttachmentRepository))
        //    .OverridePropertyName(nameof(CreateLectureModel.SupportedAttachmentUrls));

        RuleFor(x => x.Model.MeetingHostExternalSpeakerModel)
            .NotNull()
            .When(x => x.Model.MeetingHostExternalSpeakerModel?.IsExternalSpeaker == true)
            .WithMessage("External speaker data is required when HasExternalSpeaker  is true.");

        RuleFor(x => x.Model.MeetingHostExternalSpeakerModel!)
            .SetValidator(new ExternalSpeakerModelValidator(lookupRepository))
            .When(x => x.Model.MeetingHostExternalSpeakerModel?.IsExternalSpeaker == true);
    }
}
