using FluentValidation;
using infra.Repository.Modules.Services.ApplicationRequests;
using Services.Error;
using static core.Enum.Enum;

namespace services.Modules.services.Validations;

public static class ApplicantNotesOnRequestValidatorExtensions
{
    public static void RuleForApplicantNotesWhenPendingCompletionOfRequirements<T>(
        this AbstractValidator<T> validator,
        Func<T, string?> requestNumberSelector,
        Func<T, string?> applicantNotesSelector,
        IApplicationInboxRequestRepository applicationInboxRequestRepository
    )
    {
        validator
            .RuleFor(x => applicantNotesSelector(x))
            .NotEmpty()
            .WithName("ApplicantNotesOnRequest")
            .WithMessage(ErrorMessages.RequiredInput)
            .MaximumLength(1000)
            .WithMessage("{PropertyName} " + ErrorMessages.CANNOT_EXCEED_CHARACTERS)
            .WhenAsync(
                async (command, cancellationToken) =>
                    await IsPendingCompletionOfRequirementsAsync(
                        requestNumberSelector(command),
                        applicationInboxRequestRepository,
                        cancellationToken
                    )
            );
    }

    public static async Task<bool> IsPendingCompletionOfRequirementsAsync(
        string? requestNumber,
        IApplicationInboxRequestRepository applicationInboxRequestRepository,
        CancellationToken cancellationToken
    )
    {
        if (string.IsNullOrWhiteSpace(requestNumber))
            return false;

        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == requestNumber,
            cancellationToken
        );

        return inbox?.FKStatusId == (int)ApplicationRequestStatus.PendingCompletionOfRequirements;
    }
}
