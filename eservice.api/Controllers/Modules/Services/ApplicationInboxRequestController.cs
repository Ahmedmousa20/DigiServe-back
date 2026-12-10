using System.Net;
using api.Filters;
using core.Entities.services;
using core.FilterParamsModels.services;
using core.Models.services;
using core.Models.Services;
using infra.UserContext;
using services.Modules.services.ApplicationInboxRequests.Commands.AssignToEmployee;
using services.Modules.services.ApplicationInboxRequests.Commands.Pick;
using services.Modules.services.ApplicationInboxRequests.Commands.RegenerateLicense;
using services.Modules.services.ApplicationInboxRequests.Commands.RestartWorkflow;
using services.Modules.services.ApplicationInboxRequests.Commands.SetVisibility;
using services.Modules.services.ApplicationInboxRequests.Commands.TakeDecision;
using services.Modules.services.ApplicationInboxRequests.Queries.GetApplicantInboxRequest;
using services.Modules.services.ApplicationInboxRequests.Queries.GetByRequestNumberAndFKServiceId;
using services.Modules.services.ApplicationInboxRequests.Queries.GetCurrentCount;
using services.Modules.services.ApplicationInboxRequests.Queries.GetInboxValidationValues;
using services.Modules.services.ApplicationInboxRequests.Queries.GetLocationRequestsByLocationId;
using services.Modules.services.ApplicationInboxRequests.Queries.GuaranteeRequestApplicationByRequestNumber;
using services.Modules.services.ApplicationInboxRequests.Queries.VerifyLicense;
using services.Modules.services.ServicesCalenders.Commands.CreateServicesCalender;
using services.Modules.services.ServicesCalenders.Commands.DeleteServicesCalenderByRequestNumber;
using services.Modules.services.ServicesCalenders.Queries.GetById;
using services.Modules.services.ServicesCalenders.Queries.GetByRequestNumber;
using static core.Enum.Enum;
using ServiceType = core.Enum.Enum.ServiceType;

namespace api.Controllers.Modules.services;

[Route("api/[controller]")]
[ApiController]
public class ApplicationInboxRequestController
    : GenericController<ApplicationInboxRequest, ApplicantInboxRequestModel, ApplicantInboxFilterParams>
{
    private readonly IUserContext userContext;
    private readonly GuaranteeRequestApplicationByRequestNumberValidator _guaranteeRequestByNumberValidator;

    public ApplicationInboxRequestController(
        IMediator mediator,
        IUserContext userContext,
        GuaranteeRequestApplicationByRequestNumberValidator guaranteeRequestByNumberValidator
    )
        : base(mediator)
    {
        this.userContext = userContext;
        _guaranteeRequestByNumberValidator = guaranteeRequestByNumberValidator;
    }

    /// <summary>
    /// Returns statistics (MyTasksCount, DecisionLogCount, ManageLinkedAccountCount)
    /// based on ApplicationInboxRequest data.
    /// </summary>
    [HttpGet("statistics")]
    [AllowAnonymous]
    public async Task<IActionResult> GetApplicantInboxRequestStatisticsAsync(
        [FromQuery] List<int>? statusIds,
        [FromQuery] int? linkedStatusId,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(
            new GetApplicantInboxRequestStatisticsQuery(statusIds, linkedStatusId),
            cancellationToken
        );

        return Ok(new ApiResponse((int)StatusCodeValue.Success, data: result));
    }

    /// <summary>
    /// سجل الطلبات الخاص بالمقر - يجلب طلبات المقر بالمعرف مع التصفية والترتيب والترقيم
    /// </summary>
    [HttpPost("location/{locationId:int}")]
    public async Task<IActionResult> GetLocationRequestsAsync(
        [FromRoute, Required] int locationId,
        [FromQuery] PagingAndSortingParams pagingAndSortingParams,
        [FromBody] LocationRequestsFilterParams filter,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(
            new GetLocationRequestsByLocationIdQuery(locationId, filter, pagingAndSortingParams),
            cancellationToken
        );

        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [Authorize(Roles = UserRoles.Internal.LicensingCsv)]
    [HttpPut("{requestNumber}/pick/{userId}")]
    public async Task<IActionResult> PickForEmployeeAsync(
        [FromRoute, Required] string requestNumber,
        [FromRoute, Required] string userId,
        CancellationToken cancellationToken = default
    )
    {
        var status = await _mediator.Send(
            new AssignApplicationInboxRequestToEmployeeCommand(requestNumber, userId.ToLower()),
            cancellationToken
        );
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: status));
    }

    [Authorize(Roles = UserRoles.Internal.LicensingCsv)]
    [HttpPut("{requestNumber}/pick")]
    public async Task<IActionResult> PickAsync(
        [FromRoute, Required] string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var status = await _mediator.Send(new PickApplicationInboxRequestCommand(requestNumber), cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: status));
    }

    //[HttpPost("pagination")]
    //[AllowAnonymous]
    //public override async Task<IActionResult> GetWithPagingAsync(
    //    [FromQuery] PagingAndSortingParams pagingAndSortingParams,
    //    [FromBody] ApplicantInboxFilterParams? filter,
    //    CancellationToken cancellationToken = default
    //)
    //{
    //    var profileIdInfo = userContext.ProfileId;

    //    var profileId = profileIdInfo.Value;
    //    //filter.CreationUserId = profileId;
    //    filter.CreationUserId = 1;

    //    var result = await _mediator
    //        .Send(
    //            new GetEntitiesWithPagingQuery<
    //                ApplicationInboxRequest,
    //                ApplicantInboxRequestModel,
    //                ApplicantInboxFilterParams
    //            >(pagingAndSortingParams, filter),
    //            cancellationToken
    //        )
    //        .ConfigureAwait(false);
    //    return Ok(new ApiResponse((int)HttpStatusCode.OK, data: result));
    //}

    [HttpPost("my-inbox")]
    public async Task<ActionResult> GetMyInbox(
        [FromBody] ApplicantInboxFilterParams filter,
        [FromQuery] PagingAndSortingParams paging
    )
    {
        var result = await _mediator.Send(
            new GetApplicantInboxWithStatusQuery(userContext.ProfileId.Value, filter, paging)
        );

        return Ok(new ApiResponse((int)HttpStatusCode.OK, data: result));
    }

    public override async Task<IActionResult> GetWithPagingAsync(
        [FromQuery] PagingAndSortingParams pagingAndSortingParams,
        [FromBody] ApplicantInboxFilterParams model,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new GetApplicantInboxWithStatusQuery(null, model, pagingAndSortingParams));

        return Ok(new ApiResponse((int)HttpStatusCode.OK, data: result));
    }

    /// <summary>
    /// Creates a decision for a workshop modification request.
    /// </summary>
    /// <param name="model">
    /// The decision data, including internal note, external note, and decision status.
    /// </param>
    /// <param name="cancellationToken">
    /// A token that can be used to cancel the operation.
    /// </param>
    /// <returns>
    /// An <see cref="IActionResult"/> containing a standard API response indicating success.
    /// </returns>
    [Authorize(Roles = UserRoles.Internal.LicensingCsv)]
    [HttpPost("decision")]
    public async Task<IActionResult> TakeDecisionAsync(
        [FromBody, Required] TakeDecisionModel model,
        CancellationToken cancellationToken = default
    )
    {
        await _mediator.Send(new TakeDecisionCommand(model), cancellationToken);
        return Ok(new ApiResponse((int)HttpStatusCode.OK));
    }

    [HttpGet("{requestNumber}/details/{fkServiceId:int}")]
    public async Task<IActionResult> GetDetailsByRequestNumberAndFKServiceId(
        [FromRoute, Required] string requestNumber,
        [FromRoute, Required] int fkServiceId,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(
            new GetByRequestNumberAndFKServiceIdQuery(requestNumber, fkServiceId),
            cancellationToken
        );

        if (result is null)
        {
            return NotFound(
                new ApiResponse(
                    status: (int)HttpStatusCode.NotFound,
                    message: "No record found for the given RequestNumber and FKServiceId."
                )
            );
        }

        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [RoleForType()]
    [HttpGet("inbox-count")]
    public async Task<IActionResult> GetDetailsByRequestNumberAndFKServiceId(
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new GetCurrentApplicationInboxRequestCountQuery(), cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [RoleForType()]
    [HttpGet("related-request-creation-approval/{requestNumber}/{processId}")]
    public async Task<IActionResult> GuaranteeRelatedRequestCreationAsync(
        [FromRoute, Required] string requestNumber,
        [FromRoute, Required] ApplicationProcessType processId,
        CancellationToken cancellationToken = default
    )
    {
        var query = new GuaranteeRequestApplicationByRequestNumberQuery(requestNumber, processId);
        var validationResult = await _guaranteeRequestByNumberValidator.ValidateAsync(query, cancellationToken);
        return Ok(
            new ApiResponse(
                status: (int)HttpStatusCode.OK,
                data: validationResult.IsValid,
                message: validationResult.Errors?.FirstOrDefault()?.ErrorMessage ?? ""
            )
        );
    }

    [RoleForType()]
    [HttpGet("get-inbox-alert-values/{requestNumber}/{serviceId}")]
    public async Task<IActionResult> GetInboxAlertValues(
        [FromRoute, Required] string requestNumber,
        [FromRoute, Required] ServiceType serviceId,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(
            new GetInboxValidationValuesQuery(requestNumber, serviceId),
            cancellationToken
        );
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [RoleForType()]
    [HttpGet("generate-license/{requestNumber}")]
    public async Task<IActionResult> GenerateLicenseForRequest(
        [FromRoute, Required] string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        await _mediator.Send(new RegenerateLicenseCommand(requestNumber), cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK));
    }

    [AllowAnonymous]
    [HttpGet("verify-license/{licenseNumber}")]
    public async Task<IActionResult> VerifyLicense(
        [FromRoute, Required] string licenseNumber,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new VerifyLicenseQuery(licenseNumber), cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [HttpPut("restart-workflow/{requestNumber}"), AllowAnonymous]
    public async Task<IActionResult> RestartWorkFlowAsync(
        [FromRoute] string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        await _mediator.Send(new RestartApplicationInboxRequestWorkflowCommand(requestNumber), cancellationToken);
        return Ok();
    }

    [HttpPut("{requestNumber}/visibility/{visible:bool}")]
    public async Task<IActionResult> SetApplicationInboxRequestAsync(
        string requestNumber,
        bool visible,
        CancellationToken cancellationToken = default
    )
    {
        await _mediator.Send(
            new SetApplicationInboxRequestVisibilityCommand(requestNumber, visible),
            cancellationToken
        );

        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK));
    }

    #region Services Calender

    /// <summary>
    /// اضافة مستندات (بوستر / صور / فيديو) لتقويم الفعاليات الخاص بالطلب
    /// </summary>
    [HttpPost("calender")]
    public async Task<IActionResult> CreateServicesCalenderAsync(
        [FromBody, Required] CreateServicesCalenderModel model,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new CreateServicesCalenderCommand(model, true), cancellationToken);

        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    /// <summary>
    /// جلب مستند تقويم الفعاليات بالمعرف
    /// </summary>
    [HttpGet("calender/{id:int}")]
    public async Task<IActionResult> GetServicesCalenderByIdAsync(
        [FromRoute, Required] int id,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new GetServicesCalenderByIdQuery(id), cancellationToken);

        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    /// <summary>
    /// جلب مستندات تقويم الفعاليات الخاصة برقم الطلب
    /// </summary>
    [HttpGet("{requestNumber}/calender")]
    public async Task<IActionResult> GetServicesCalenderByRequestNumberAsync(
        [FromRoute, Required] string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(
            new GetServicesCalenderByRequestNumberQuery(requestNumber),
            cancellationToken
        );

        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    /// <summary>
    /// حذف مستندات تقويم الفعاليات الخاصة برقم الطلب مع مرفقاتها
    /// </summary>
    [HttpDelete("{requestNumber}/calender")]
    public async Task<IActionResult> DeleteServicesCalenderByRequestNumberAsync(
        [FromRoute, Required] string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var deletedCount = await _mediator.Send(
            new DeleteServicesCalenderByRequestNumberCommand(requestNumber, true),
            cancellationToken
        );

        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: deletedCount));
    }

    #endregion
}
