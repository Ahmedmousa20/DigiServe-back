using core.Models.services;
using FluentValidation;
using infra.Repository.Modules.Services.ApplicationRequests;
using Services.Error;
using services.Modules.services.Validations;
using static core.Enum.Enum;

namespace services.Modules.services.ApplicationInboxRequests.Queries.GuaranteeRequestApplicationByRequestNumber;

public sealed class GuaranteeRequestApplicationByRequestNumberValidator
    : AbstractValidator<GuaranteeRequestApplicationByRequestNumberQuery>
{
    public GuaranteeRequestApplicationByRequestNumberValidator(
        IApplicationInboxRequestRepository applicationInboxRequestRepository
    )
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.RequestNumber).NotNull().NotEmpty();

        RuleFor(x => new RequestNumberRequestModel(x.RequestNumber))
            .SetValidator(x => new RequestNumberValidator(applicationInboxRequestRepository));

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                    await GuaranteeMainRequestIsLicenseIssuedAsync(
                        applicationInboxRequestRepository,
                        req.RequestNumber,
                        ct
                    )
            )
            .WithMessage(ErrorMessages.Guarantee_Request_ModificationOrCancellation_NotAllowed_ForCancelledOrRejected);

        #region VisaAttestation
        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                    await GuaranteeMainRequestIsLicenseIssuedAsync(
                        applicationInboxRequestRepository,
                        req.RequestNumber,
                        ct
                    )
            )
            .WithMessage(ErrorMessages.CAN_NOT_APPLY_VISA_REQUEST_BEFORE_REQUEST_LICENSE_ISSUED)
            .When(x => x.ProcessId == ApplicationProcessType.VisaAttestation);

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    var inProgressCancellationAndModificationCount = await applicationInboxRequestRepository.CountAsync(
                        x =>
                            x.ParentRequestNumber == req.RequestNumber
                            && (
                                x.ProcessId == (int)ApplicationProcessType.Modification
                                || x.ProcessId == (int)ApplicationProcessType.Cancellation
                            )
                            && x.FKStatusId != (int)ApplicationRequestStatus.RequestRejected
                            && x.FKStatusId != (int)ApplicationRequestStatus.RequestClosedPaymentInvoiceExpired
                            && x.FKStatusId != (int)ApplicationRequestStatus.LicenseIssued
                    );

                    return ++inProgressCancellationAndModificationCount <= 1;
                }
            )
            .WithMessage(
                ErrorMessages.CAN_NOT_APPLY_VISA_REQUEST_BECAUSE_MAIN_REQUEST_STILL_HAVE_INPROGRESS_CANCELLATION_OR_MODIFICATION_REQUEST
            )
            .When(x => x.ProcessId == ApplicationProcessType.VisaAttestation);

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                    await GuaranteeMainRequestHasNotStartedYetAsync(
                        applicationInboxRequestRepository,
                        req.RequestNumber,
                        ct
                    )
            )
            .WithMessage(ErrorMessages.CAN_NOT_APPLY_VISA_REQUEST_AFTER_MAIN_REQUEST_START_DATE)
            .When(x => x.ProcessId == ApplicationProcessType.VisaAttestation);
        #endregion

        //RuleFor(x => x)
        //    .MustAsync(
        //        async (req, ct) =>
        //            await GuaranteeMainRequestDonNotHaveTwoModificationRequestIsLicenseIssuedAsync(
        //                applicationInboxRequestRepository,
        //                req.RequestNumber,
        //                ct
        //            )
        //    )
        //    .WithMessage(ErrorMessages.Guarantee_Request_Modification_LimitExceeded)
        //    .When((req) => req.ProcessId == ApplicationProcessType.Modification);

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                    await GuaranteeMainRequestDonNotHaveInProgressCancellationRequestAndIsLicenseIssuedAsync(
                        applicationInboxRequestRepository,
                        req.RequestNumber,
                        ct
                    )
            )
            .WithMessage(ErrorMessages.Guarantee_Request_Cancellation_LimitExceeded)
            .When(
                (req) =>
                    req.ProcessId == ApplicationProcessType.Cancellation
                    || req.ProcessId == ApplicationProcessType.Modification
            );

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                    await GuaranteeMainRequestDonNotHaveInbrogressModificationRequestAsync(
                        applicationInboxRequestRepository,
                        req.RequestNumber,
                        ct
                    )
            )
            .WithMessage(ErrorMessages.Guarantee_Request_Modification_NotAllowed_InProgressExists)
            .When(x =>
                x.ProcessId == ApplicationProcessType.Modification || x.ProcessId == ApplicationProcessType.Cancellation
            );

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                    await GuaranteeMainRequestDonNotHaveInbrogressCancellaitionRequestAsync(
                        applicationInboxRequestRepository,
                        req.RequestNumber,
                        ct
                    )
            )
            .WithMessage(ErrorMessages.Guarantee_Request_CANCELLATION_NotAllowed_InProgressExists)
            .When(x => x.ProcessId == ApplicationProcessType.Cancellation);
    }

    private async Task<bool> GuaranteeMainRequestIsLicenseIssuedAsync(
        IApplicationInboxRequestRepository applicationInboxRequestRepository,
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        return await applicationInboxRequestRepository.AnyAsync(
            x =>
                x.RequestNumber == requestNumber
                && (
                    x.FKStatusId == (int)ApplicationRequestStatus.LicenseIssued
                    || x.FKStatusId == (int)ApplicationRequestStatus.AwaitingForPreviewCivilDefense
                    || x.FKStatusId == (int)ApplicationRequestStatus.AwaitingForReAttachCivilDefense
                    || x.FKStatusId == (int)ApplicationRequestStatus.AwaitingForAttachCivilDefense
                ),
            cancellationToken
        );
    }

    /// <summary>
    /// Returns true only when the main request's event start date is still in the future.
    /// </summary>
    private async Task<bool> GuaranteeMainRequestHasNotStartedYetAsync(
        IApplicationInboxRequestRepository applicationInboxRequestRepository,
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var today = DateTime.UtcNow.Date;

        return await applicationInboxRequestRepository.AnyAsync(
            x =>
                x.RequestNumber == requestNumber
                && x.IssueDateGregorian.HasValue
                && x.IssueDateGregorian.Value.Date > today,
            cancellationToken
        );
    }

    private async Task<bool> GuaranteeMainRequestDonNotHaveTwoModificationRequestIsLicenseIssuedAsync(
        IApplicationInboxRequestRepository applicationInboxRequestRepository,
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var modificationCount = await applicationInboxRequestRepository.CountAsync(
            x => x.ParentRequestNumber == requestNumber && x.ProcessId == (int)ApplicationProcessType.Modification,
            cancellationToken
        );

        return ++modificationCount <= 2;
    }

    private async Task<bool> GuaranteeMainRequestDonNotHaveInProgressCancellationRequestAndIsLicenseIssuedAsync(
        IApplicationInboxRequestRepository applicationInboxRequestRepository,
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var inProgressCancellationCount = await applicationInboxRequestRepository.CountAsync(
            x =>
                x.ParentRequestNumber == requestNumber
                && x.ProcessId == (int)ApplicationProcessType.Cancellation
                && (
                    x.FKStatusId != (int)ApplicationRequestStatus.RequestRejected
                    && x.FKStatusId != (int)ApplicationRequestStatus.RequestClosedPaymentInvoiceExpired
                ),
            cancellationToken
        );

        return ++inProgressCancellationCount <= 1;
    }

    private async Task<bool> GuaranteeMainRequestDonNotHaveInbrogressModificationRequestAsync(
        IApplicationInboxRequestRepository applicationInboxRequestRepository,
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        return !await applicationInboxRequestRepository.AnyAsync(
            x =>
                x.ParentRequestNumber == requestNumber
                && x.ProcessId == (int)ApplicationProcessType.Modification
                && x.FKStatusId != (int)ApplicationRequestStatus.LicenseIssued
                && x.FKStatusId != (int)ApplicationRequestStatus.RequestRejected,
            cancellationToken
        );
    }

    private async Task<bool> GuaranteeMainRequestDonNotHaveInbrogressCancellaitionRequestAsync(
        IApplicationInboxRequestRepository applicationInboxRequestRepository,
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        return !await applicationInboxRequestRepository.AnyAsync(
            x =>
                x.ParentRequestNumber == requestNumber
                && x.ProcessId == (int)ApplicationProcessType.Cancellation
                && x.FKStatusId != (int)ApplicationRequestStatus.LicenseIssued
                && x.FKStatusId != (int)ApplicationRequestStatus.RequestRejected,
            cancellationToken
        );
    }
}
