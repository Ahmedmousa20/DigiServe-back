using core.Extensions;
using core.Models.services;
using core.Models.Services.Meetings.Gatherings.Modification.WriteModels;
using FluentValidation;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Meetings.Gatherings.New;
using Services.Error;
using services.Modules.services.Meetings.Validations.Modification.Draft;
using services.Modules.services.Validations;

namespace services.Modules.services.Meetings.Gatherings.Modification.Commands.SaveDraft;

public sealed class SaveGatheringModificationAsDraftValidator
    : AbstractValidator<SaveGatheringModificationAsDraftCommand>
{
    public SaveGatheringModificationAsDraftValidator(
        IGatheringRepository gatheringRepository,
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
            .Must(x => x.CanDeserialize<CreateGatheringModificationModel>())
            .WithMessage(ErrorMessages.INVALID_SERVICE_MODEL);

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateGatheringModificationModel>());

        RuleFor(x =>
                x.Model.JsonValue.Deserialize<CreateGatheringModificationModel>().MeetingRequestModificationReasonModel
            )
            .SetValidator(new MeetingRequestModificationReasonDraftValidator());
        RuleFor(x => x.Model.JsonValue.Deserialize<CreateGatheringModificationModel>())
            .MustAsync(
                async (model, ct) =>
                {
                    return await gatheringRepository.AnyAsync(x => x.Id == model.FkParentId, ct);
                }
            );

        RuleFor(x => new RequestNumberRequestModel(x.Model.RequestNumber))
            .SetValidator(new RequestNumberValidator(applicationInboxRequestRepository))
            .When(x => x.Model.RequestNumber.HasValue());
    }
}
