using core.Extensions;
using core.Models.services;
using core.Models.Services.Meetings.Workshops.Modification.WriteModels;
using FluentValidation;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Meetings.Workshops.New;
using Services.Error;
using services.Modules.services.Meetings.Validations.Modification.Draft;
using services.Modules.services.Validations;

namespace services.Modules.services.Meetings.Workshops.Modification.Commands.SaveDraft;

public sealed class SaveWorkshopModificationAsDraftValidator : AbstractValidator<SaveWorkshopModificationAsDraftCommand>
{
    public SaveWorkshopModificationAsDraftValidator(
        IWorkshopRepository workshopRepository,
        IApplicationInboxRequestRepository applicationInboxRequestRepository
    )
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.Model)
            .NotNull()
            .WithMessage(ErrorMessages.INVALID_SERVICE_MODEL)
            .Must(m => m.JsonValue.HasValue())
            .WithMessage(ErrorMessages.INVALID_SERVICE_MODEL);

        RuleFor(x => x.Model.JsonValue)
            .Must(x => x.CanDeserialize<CreateWorkshopModificationModel>())
            .WithMessage(ErrorMessages.INVALID_SERVICE_MODEL);

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateWorkshopModificationModel>());

        RuleFor(x =>
                x.Model.JsonValue.Deserialize<CreateWorkshopModificationModel>().MeetingRequestModificationReasonModel
            )
            .SetValidator(new MeetingRequestModificationReasonDraftValidator());
        RuleFor(x => x.Model.JsonValue.Deserialize<CreateWorkshopModificationModel>())
            .MustAsync(
                async (model, ct) =>
                {
                    return await workshopRepository.AnyAsync(x => x.Id == model.FKParentId, ct);
                }
            );

        RuleFor(x => new RequestNumberRequestModel(x.Model.RequestNumber))
            .SetValidator(new RequestNumberValidator(applicationInboxRequestRepository))
            .When(x => x.Model.RequestNumber.HasValue());
    }
}
