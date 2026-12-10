using infra.Repository.Modules.Services.ApplicationRequests;
using integration.Contracts;
using integration.Models;
using integration.Service;
using Quartz;
using services.Modules.services.ApplicationInboxRequests.Commands.UpdateCancellationRequest;
using services.Modules.services.ApplicationInboxRequests.Commands.UpdateModificationRequest;
using services.Modules.services.ApplicationInboxRequests.Commands.UpdateNewRequest;
using services.Modules.services.ApplicationInboxRequests.Commands.UpdateVisaRequest;
using static core.Enum.Enum;

namespace api.Controllers.Integration;

[Route("api/flowable")]
public class FlowableController : ControllerBase
{
    private readonly IWorkflowService _workflowService;
    private readonly IMediator _mediator;
    private readonly IApplicationInboxRequestRepository _applicationInboxRequestRepository;
    private readonly ISchedulerFactory _schedulerFactory;

    public FlowableController(
        IWorkflowService workflowService,
        IMediator mediator,
        IApplicationInboxRequestRepository applicationInboxRequestRepository,
        ISchedulerFactory schedulerFactory
    )
    {
        _workflowService = workflowService;
        _mediator = mediator;
        _applicationInboxRequestRepository = applicationInboxRequestRepository;
        _schedulerFactory = schedulerFactory;
    }

    /// <summary>
    /// Start new applicant request workflow.
    /// </summary>
    [HttpPost("start")]
    [AllowAnonymous]
    public async Task<IActionResult> StartAsync([FromBody] StartProcessRequestModel model, CancellationToken ct)
    {
        var processInstanceId = await _workflowService.StartApplicantRequestAsync(model, ct);
        return Ok(new { model.RequestNumber, processInstanceId });
    }

    [HttpPost("task/{taskId}/complete")]
    [AllowAnonymous]
    public async Task<IActionResult> CompleteTask(
        string taskId,
        [FromBody] CompleteDecisionRequestModel request,
        CancellationToken ct
    )
    {
        await _workflowService.CompleteApprovalTaskAsync(
            taskId,
            request.Decision,
            request.CurrentUserId,
            request.Role,
            request.ForcedReviewLevel,
            ct
        );

        return NoContent();
    }

    /// <summary>
    /// Complete approval task (employee / manager / general manager).
    /// </summary>
    [HttpPost("task/{taskId}/pick/{userId}")]
    [AllowAnonymous]
    public async Task<IActionResult> AssignAsync(
        [FromRoute, Required] string taskId,
        [FromRoute, Required] string userId,
        CancellationToken ct
    )
    {
        await _workflowService.PickByTaskIdAsync(taskId, userId, ct);

        return NoContent();
    }

    /// <summary>
    /// Called after citizen updates application.
    /// </summary>
    [HttpPost("{processInstanceId}/applicant-updated")]
    [AllowAnonymous]
    public async Task<IActionResult> CitizenUpdated(string processInstanceId, CancellationToken ct)
    {
        await _workflowService.FireMessageAsync(
            new FireFlowableMessageContract()
            {
                ProcessInstanceId = processInstanceId,
                MessageType = FlowableMessage.CitizenUpdated,
            },
            ct
        );
        return NoContent();
    }

    /// <summary>
    /// Called after citizen updates application.
    /// </summary>
    [HttpPost("{processInstanceId}/civil-defense-attached")]
    [AllowAnonymous]
    public async Task<IActionResult> FireCivilDefenseAttached(string processInstanceId, CancellationToken ct)
    {
        await _workflowService.FireMessageAsync(
            new FireFlowableMessageContract()
            {
                ProcessInstanceId = processInstanceId,
                MessageType = FlowableMessage.CivilDefenseAttached,
            },
            ct
        );
        return NoContent();
    }

    ///// <summary>
    ///// Called after payment gateway confirms payment.
    ///// </summary>
    //[HttpPost("{requestNumber}/payment-completed")]
    //[AllowAnonymous]
    //public async Task<IActionResult> PaymentCompleted(string requestNumber, CancellationToken ct)
    //{
    //    var inbox = await _applicationInboxRequestRepository.FindByConditionAsync(
    //        x => x.RequestNumber == requestNumber,
    //        ct
    //    );

    //    await _workflowService.FireMessageAsync(
    //        new FireFlowableMessageContract()
    //        {
    //            ProcessInstanceId = inbox.ProcessInstanceId,
    //            MessageType = FlowableMessage.PaymentCompleted,
    //        },
    //        ct
    //    );
    //    await ApplicationInboxRequestFeesPaidJob.StartTrigger(
    //        _schedulerFactory,
    //        new ApplicationInboxRequestFeesPaidJobData()
    //        {
    //            RequestNumber = requestNumber,
    //            Fees = new Random().Next(300, 50_000),
    //        }
    //    );
    //    return NoContent();
    //}

    [HttpPost("new/callback")]
    [AllowAnonymous]
    public async Task<IActionResult> NewRequestCallbackAsync(
        [FromBody] FlowableCallbackModel model,
        CancellationToken ct
    )
    {
        await _mediator.Send(new UpdateNewApplicationInboxRequestCommand(model));
        return Ok();
    }

    [HttpPost("modification/callback")]
    [AllowAnonymous]
    public async Task<IActionResult> ModificationRequestCallbackAsync(
        [FromBody] ModificationFlowableCallbackModel model,
        CancellationToken ct
    )
    {
        await _mediator.Send(new UpdateModificationApplicationInboxRequestCommand(model));
        return Ok();
    }

    [HttpPost("cancellation/callback")]
    [AllowAnonymous]
    public async Task<IActionResult> CancellationRequestCallbackAsync(
        [FromBody] FlowableCallbackModel model,
        CancellationToken ct
    )
    {
        await _mediator.Send(new UpdateCancellationApplicationInboxRequestCommand(model));
        return Ok();
    }

    [HttpPost("visa/callback")]
    [AllowAnonymous]
    public async Task<IActionResult> VisaRequestCallbackAsync(
        [FromBody] FlowableCallbackModel model,
        CancellationToken ct
    )
    {
        await _mediator.Send(new UpdateVisaApplicationInboxRequestCommand(model));
        return Ok();
    }
}
