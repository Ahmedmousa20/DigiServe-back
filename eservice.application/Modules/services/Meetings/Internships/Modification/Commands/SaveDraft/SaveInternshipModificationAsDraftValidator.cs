using core.Extensions;
using core.Models.services;
using core.Models.Services.Meetings.Internships.Modification.WriteModels;
using FluentValidation;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Meetings.Internships.New;
using Services.Error;
using services.Modules.services.Meetings.Validations.Modification.Draft;
using services.Modules.services.Validations;

namespace services.Modules.services.Meetings.Internships.Modification.Commands.SaveDraft;

public sealed class SaveInternshipModificationAsDraftValidator
    : AbstractValidator<SaveInternshipModificationAsDraftCommand>
{
    public SaveInternshipModificationAsDraftValidator(
        IInternshipRepository internshipRepository,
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
            .Must(x => x.CanDeserialize<CreateInternshipModificationModel>())
            .WithMessage(ErrorMessages.INVALID_SERVICE_MODEL);

        RuleFor(x => x.Model.JsonValue.Deserialize<CreateInternshipModificationModel>());

        RuleFor(x =>
                x.Model.JsonValue.Deserialize<CreateInternshipModificationModel>().MeetingRequestModificationReasonModel
            )
            .SetValidator(new MeetingRequestModificationReasonDraftValidator());
        RuleFor(x => x.Model.JsonValue.Deserialize<CreateInternshipModificationModel>())
            .MustAsync(
                async (model, ct) =>
                {
                    return await internshipRepository.AnyAsync(x => x.Id == model.FKParentId, ct);
                }
            );

        RuleFor(x => new RequestNumberRequestModel(x.Model.RequestNumber))
            .SetValidator(new RequestNumberValidator(applicationInboxRequestRepository))
            .When(x => x.Model.RequestNumber.HasValue());
    }
}
