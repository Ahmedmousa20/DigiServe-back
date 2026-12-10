using AutoMapper;
using core.Models.services;
using infra.Repository.Modules.Orders;
using infra.Repository.Modules.Services.ApplicationRequests;
using MediatR;
using services.Modules.services.ApplicationInboxRequests.Queries.GetApplicantInboxRequest;
using static core.Enum.Enum;

namespace services.Modules.services.ApplicationInboxRequests.Queries.GetApplicantInboxRequestStatistics;

public class GetApplicantInboxRequestStatisticsHandler
    : IRequestHandler<GetApplicantInboxRequestStatisticsQuery, ApplicantInboxRequestStatisticsModel>
{
    private readonly IApplicationInboxRequestRepository _applicationInboxRequestRepository;

    private readonly ILinkedAccountRepository _linkedAccountRepository;
    private readonly IMapper _mapper;

    public GetApplicantInboxRequestStatisticsHandler(
        IApplicationInboxRequestRepository applicationInboxRequestRepository,
        ILinkedAccountRepository linkedAccountRepository,
        IMapper mapper
    )
    {
        _applicationInboxRequestRepository = applicationInboxRequestRepository;
        _linkedAccountRepository = linkedAccountRepository;

        _mapper = mapper;
    }

    public async Task<ApplicantInboxRequestStatisticsModel> Handle(
        GetApplicantInboxRequestStatisticsQuery request,
        CancellationToken cancellationToken
    )
    {
        var myTasksStatusIds = new int[]
        {
            (int)ApplicationStatusEnum.PendingRequestSelection,
            (int)ApplicationStatusEnum.AwaitingResponsibleDecision,
            (int)ApplicationStatusEnum.AwaitingManagerDecision,
            (int)ApplicationStatusEnum.ReturnedAfterCompletingRequirements,
            (int)ApplicationStatusEnum.AwaitingModification,
            (int)ApplicationStatusEnum.ReturnedAfterModification,
            (int)ApplicationStatusEnum.PendingCompletionOfRequirements,
        };

        var decisionLogStatusIds = new int[]
        {
            (int)ApplicationStatusEnum.CanceledRequest, // 19
            (int)ApplicationStatusEnum.RequestRejected, // 7
            (int)ApplicationStatusEnum.LicenseIssued, // 5
            (int)ApplicationStatusEnum.RequestClosedPaymentInvoiceExpired, // 6
            (int)ApplicationStatusEnum.PendingCompletionOfRequirements, // 3
            (int)ApplicationStatusEnum.PendingInvoicePayment, // 4
            (int)ApplicationStatusEnum.AwaitingResponsibleDecision, // 10
            (int)ApplicationStatusEnum.PendingRequestSelection, // 9
            (int)ApplicationStatusEnum.ReturnedAfterModification, // 15
            (int)ApplicationStatusEnum.AwaitingModification, // 14
            (int)ApplicationStatusEnum.ReturnedAfterCompletingRequirements, // 13
            (int)ApplicationStatusEnum.AwaitingGeneralManagerDecision, // 12
            (int)ApplicationStatusEnum.AwaitingManagerDecision, // 11
        };

        var finalRequestsStatusIds = new int[]
        {
            (int)ApplicationStatusEnum.CanceledRequest,
            (int)ApplicationStatusEnum.LicenseIssued,
            (int)ApplicationStatusEnum.RequestRejected,
            (int)ApplicationStatusEnum.ReturnedForModification,
            (int)ApplicationStatusEnum.PendingInvoicePayment,
            (int)ApplicationStatusEnum.AwaitingGeneralManagerDecision,
            (int)ApplicationStatusEnum.ReturnedAfterModification,
            (int)ApplicationStatusEnum.AwaitingModification,
            (int)ApplicationStatusEnum.ReturnedAfterCompletingRequirements,
            (int)ApplicationStatusEnum.AwaitingManagerDecision,
            (int)ApplicationStatusEnum.AwaitingResponsibleDecision,
            (int)ApplicationStatusEnum.PendingRequestSelection,
            (int)ApplicationStatusEnum.PendingCompletionOfRequirements,
            (int)ApplicationStatusEnum.AwaitingLicensingOfficialToReviewCivilDefenseRequirements,
            (int)ApplicationStatusEnum.ReturnedAfterApplicantCorrectTheCivilDefenseRequirements,
            (int)ApplicationRequestStatus.AwaitingForAttachCivilDefense,
            (int)ApplicationStatusEnum.RequestClosedPaymentInvoiceExpired,
            (int)ApplicationStatusEnum.ReturnedForModificationToManager,
        };

        // Call the repository method and deconstruct the ValueTuple
        var (decisionLogCount, myTasksCount, finalRequestsCount) =
            await _applicationInboxRequestRepository.GetByStatisticsIdsAsync(
                request.StatusIds,
                decisionLogStatusIds,
                finalRequestsStatusIds,
                cancellationToken
            );
        int manageLinkedAccountCount = await _linkedAccountRepository.GetCountLinkedAccount(
            (int)LinkedAccountStatus.WaitingForLinked,
            cancellationToken
        );

        // Return your model
        return new ApplicantInboxRequestStatisticsModel
        {
            DecisionLogCount = decisionLogCount,
            MyTasksCount = myTasksCount,
            ManageLinkedAccountCount = manageLinkedAccountCount,
            FinalRequestsCount = finalRequestsCount,
        };
    }
}
