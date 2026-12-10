using core.Entities.Accounts;
using core.FilterParamsModels.Accounts.LinkedAccounts;
using core.Models.Orders;
using core.Models.Payments;
using services.Modules.Accounts.LinkedAccount.Commands.ToggleLinkedAccountServiceSuspensionCommand;
using services.Modules.Accounts.LinkedAccount.Commands.Update;
using services.Modules.Accounts.LinkedAccount.Queries.GetAdminLinkedAccounts;
using services.Modules.Accounts.LinkedAccount.Queries.GetLinkedAccount;
using services.Modules.Accounts.LinkedAccount.Queries.GetLinkedAccountExternalUsers;
using services.Modules.Accounts.LinkedAccount.Queries.GetLinkedAccountUserProfile;
using services.Modules.Accounts.LinkedAccounts.Commands.GenerateLinkedAccountDocId;
using services.Modules.Accounts.LinkedAccounts.Commands.RefreshLinkedAccount;
using services.Modules.Accounts.LinkedAccounts.Commands.Register;
using services.Modules.Accounts.Profiles.Queries;
using services.Modules.Accounts.Profiles.Queries.GetEntityAccountDetails;
using services.Modules.Payments.Invoices.Commands.PayForLinkedAccount;

namespace api.Controllers.Modules.Orders;

[ApiController]
[Route("api/linked-accounts")]
public class LinkedAccountController : GenericController<LinkedAccount, LinkedAccountModel, LinkedAccountFilterParams>
{
    public LinkedAccountController(IMediator mediator)
        : base(mediator) { }

    [Authorize]
    [HttpPost("company")]
    public async Task<IActionResult> PostAsync(
        [Required][FromBody] RegisterLinkedAccountModel model,
        CancellationToken cancellationToken = default
    ) =>
        Ok(
            new ApiResponse(
                (int)StatusCodeValue.Success,
                data: await _mediator.Send(new RegisterLinkedAccountCommand(model), cancellationToken)
            )
        );

    //[Authorize]
    [HttpGet("checking"), Authorize]
    public async Task<IActionResult> Check(
        [FromQuery] CheckingActivitiesCommercialRegisterCommand query,
        CancellationToken cancellationToken
    )
    {
        var result = await _mediator.Send(query, cancellationToken);

        return Ok(new ApiResponse((int)StatusCodeValue.Success, data: result));
    }

    /// <summary>
    /// Retrieves the linked account details for the specified user ID.
    /// </summary>
    /// <param name="id">The <see cref="UserProfile.FkUserId"/> used to identify the linked account.</param>
    /// <param name="cancellationToken">Optional cancellation token for the async operation.</param>
    /// <returns>
    /// Returns a 200 OK response with a <see cref="LinkedAccountModel"/> inside an <see cref="ApiResponse"/>
    /// if found; otherwise, returns a suitable error response.
    /// </returns>
    [HttpGet("details/{linkedAccountId:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetLinkedAccountModel(
        [FromRoute][Required] int linkedAccountId,
        CancellationToken cancellationToken = default
    )
    {
        var model = await _mediator.Send(new GetLinkedAccountQuery(linkedAccountId), cancellationToken);

        if (model == null)
            return NotFound(new ApiResponse((int)StatusCodeValue.NotFound, "Linked account not found."));

        return Ok(new ApiResponse((int)StatusCodeValue.Success, data: model));
    }

    [Authorize]
    [HttpPut("token/{linkedAccountId:int}")]
    public async Task<IActionResult> RefreshTokenByInkedAccountIdAsync(
        [FromRoute, Required] int linkedAccountId,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new RefreshLinkedAccountCommand(linkedAccountId), cancellationToken);
        return Ok(new ApiResponse((int)StatusCodeValue.Success, data: result));
    }

    [HttpPut("linkedaccountstatus")]
    public async Task<IActionResult> UpdateLinkedAccountModel(
        [FromQuery] UpdateLinkedAccountModel updateModel,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new UpdateLinkedAccountCommand(updateModel), cancellationToken);

        return Ok(new ApiResponse((int)StatusCodeValue.Success, data: result));
    }

    [HttpPost("getwithPaging")]
    [AllowAnonymous]
    public async Task<IActionResult> GetWithPagingAsync(
        [FromQuery] PagingAndSortingParams pagingAndSortingParams,
        [FromBody] LinkedAccountExternalUsersFilterParams? filter,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(
            new GetLinkedAccountExternalUsersQuery(pagingAndSortingParams, filter),
            cancellationToken
        );

        return Ok(ApiResponse<PaginatedResult<LinkedAccountExternalUsers>>.Success(result));
    }

    [Authorize]
    [HttpPost("admin-paging")]
    public async Task<IActionResult> GetAdminLinkedAccountsAsync(
        [FromQuery] PagingAndSortingParams pagingAndSortingParams,
        [FromBody] AdminLinkedAccountFilterParams? filter,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(
            new GetAdminLinkedAccountsQuery(pagingAndSortingParams, filter),
            cancellationToken
        );

        return Ok(ApiResponse<PaginatedResult<AdminLinkedAccount>>.Success(result));
    }

    [HttpGet("{id:int}")]
    public override async Task<IActionResult> Get(
        [Required][FromRoute] int id,
        CancellationToken cancellationToken = default
    )
    {
        var model = await _mediator.Send(new GetLinkedAccountQuery(id), cancellationToken);
        return Ok(new ApiResponse((int)StatusCodeValue.Success, data: model));
    }

    [HttpGet("linkedaccountuserprofile/{linkedAccountIdUserProfile:int}")]
    public async Task<IActionResult> GetLinkedAccountUserProfileModel(
        [FromRoute][Required] int linkedAccountIdUserProfile,
        CancellationToken cancellationToken = default
    )
    {
        var model = await _mediator.Send(
            new GetLinkedAccountUserProfileQuery(linkedAccountIdUserProfile),
            cancellationToken
        );

        if (model == null)
            return NotFound(new ApiResponse((int)StatusCodeValue.NotFound, "Linked account user profile not found."));

        return Ok(new ApiResponse((int)StatusCodeValue.Success, data: model));
    }

    /// <summary>
    /// Handles toggling the service suspension status for a linked account.
    /// When executed, this handler retrieves the linked account by its ID,
    /// switches the <see cref="LinkedAccount.IsServiceSuspended"/> flag between true and false,
    /// commits the transaction, and returns the updated status.
    /// </summary>
    ///
    [HttpPut("toggle-service-suspension/{id:int}")]
    public async Task<IActionResult> ToggleServiceSuspensionAsync(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new ToggleLinkedAccountServiceSuspensionCommand(id), cancellationToken);

        return Ok(ApiResponse<bool>.Success(result));
    }

    [HttpGet("GetProfileData/{id:int?}")]
    public async Task<IActionResult> GetCurrentProfile(
        int? id,
        CancellationToken cancellationToken = default)
    {
        var model = await _mediator.Send(new GetCurrentProfileQuery(id), cancellationToken);
        return Ok(new ApiResponse((int)StatusCodeValue.Success, data: model));
    }

    [HttpGet("entity-account-details/{linkedAccountId:int}")]
    public async Task<IActionResult> GetEntityAccountDetails(
        int linkedAccountId,
        CancellationToken cancellationToken = default
    )
    {
        var model = await _mediator.Send(new GetEntityAccountDetailsQuery(linkedAccountId), cancellationToken);
        return Ok(new ApiResponse((int)StatusCodeValue.Success, data: model));
    }

    [HttpPut("generate-linked-account-template")]
    public async Task<IActionResult> UpdateLinkedAccountModel(
        int linkedAccountId,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new GenerateLinkedAccountDocIdCommand(linkedAccountId), cancellationToken);

        return Ok(new ApiResponse((int)StatusCodeValue.Success, data: result));
    }

    [HttpPut("pay-invoice")]
    public async Task<IActionResult> PayInvoiceForLinkedAccountAsync(
        [FromBody, Required] PayInvoiceModel model,
        CancellationToken cancellationToken = default
    )
    {
        // 🔥 LOG EVERYTHING (IIS FRIENDLY)
        await System.IO.File.AppendAllTextAsync(
            @"C:\Logs\TahseelPayLinkedAccountCallback.log",
            $"""
            ================================
            DATE: {DateTime.Now}

            STAGE:
            TAHSEEL CALLED [PUT api/linked-accounts/pay-invoice] SUCCESSFULLY

            REQUEST ID:
            {model.RequestId}

            AMOUNT:
            {model.Amount}

            ================================

            """
        );

        var result = await _mediator.Send(new PayForLinkedAccountCommand(model), cancellationToken);

        await System.IO.File.AppendAllTextAsync(
            @"C:\Logs\TahseelPayLinkedAccountCallback.log",
            $"""
            ================================
            DATE: {DateTime.Now}

            STAGE:
            [PUT api/linked-accounts/pay-invoice] FINISHED SUCCESSFULLY WITHOUT ANY ERROR OR EXCEPTION

            REQUEST ID:
            {model.RequestId}

            AMOUNT:
            {model.Amount}

            ================================

            """
        );

        return Ok(result);
    }
}
