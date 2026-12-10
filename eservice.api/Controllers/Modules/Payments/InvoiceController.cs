using System.Net;
using api.Filters;
using core.Entities.Payments;
using core.Models.Payments;
using services.Modules.Payments.Invoices.Commands.CreateForApplicationInboxRequest;
using services.Modules.Payments.Invoices.Commands.CreateForLinkedAccount;
using services.Modules.Payments.Invoices.Commands.Renew;
using services.Modules.Payments.Invoices.Queries.GetExpiredInvoice;
using static core.Enum.Enum;

namespace api.Controllers.Modules.Payments;

[Route("api/[controller]")]
[ApiController]
public class InvoiceController : GenericController<Invoice, InvoiceModel, BaseFilterParams>
{
    private readonly IMediator _mediator;

    public InvoiceController(IMediator mediator)
        : base(mediator)
    {
        _mediator = mediator;
    }

    [HttpPost(), RoleForType, ApiExplorerSettings(IgnoreApi = true)]
    public override Task<IActionResult> PostAsync(
        [FromBody, Required] InvoiceModel model,
        CancellationToken cancellationToken = default
    ) => base.PostAsync(model, cancellationToken);

    [HttpPost(), RoleForType, ApiExplorerSettings(IgnoreApi = true)]
    public override Task<IActionResult> PutAsync(
        [FromBody, Required] InvoiceModel model,
        CancellationToken cancellationToken = default
    ) => base.PutAsync(model, cancellationToken);

    [HttpPost(), RoleForType, ApiExplorerSettings(IgnoreApi = true)]
    public override Task<IActionResult> Delete(
        [FromRoute, Required] int id,
        CancellationToken cancellationToken = default
    ) => base.Delete(id, cancellationToken);

    // =========================
    // 🔥 CLEAN MEDIATOR ENTRY POINT
    // =========================
    [HttpPost("pay"), AllowAnonymous]
    public async Task<ActionResult<ApiResponse<InvoiceModel>>> PayForRequestAsync(
        [Required][FromBody] PayInvoiceModel model,
        CancellationToken cancellationToken = default
    )
    {
        // 🔥 LOG EVERYTHING (IIS FRIENDLY)
        await System.IO.File.AppendAllTextAsync(
            @"C:\Logs\TahseelPayCallback.log",
            $"""
            ================================
            DATE: {DateTime.Now}

            STAGE:
            TAHSEEL CALLED [POST api/Invoice/pay] SUCCESSFULLY

            REQUEST ID:
            {model.RequestId}

            AMOUNT:
            {model.Amount}

            ================================

            """
        );

        var result = await _mediator.Send(new ResolveInvoicePaymentCommand(model), cancellationToken);

        await System.IO.File.AppendAllTextAsync(
            @"C:\Logs\TahseelPayCallback.log",
            $"""
            ================================
            DATE: {DateTime.Now}

            STAGE:
            [POST api/Invoice/pay] FINISHED SUCCESSFULLY WITHOUT ANY ERROR OR EXCEPTION

            REQUEST ID:
            {model.RequestId}

            AMOUNT:
            {model.Amount}

            ================================

            """
        );

        return Ok(result);
    }

    [HttpPost("create-invoice-only")]
    [AllowAnonymous]
    public async Task<ActionResult> CreateInvoiceOnly(
        [FromBody] CreateInvoiceOnlyRequest model,
        CancellationToken cancellationToken
    )
    {
        await _mediator.Send(
            new CreateInvoiceApplicationInboxRequestCommand(
                model.RequestNumber,
                model.ServiceType,
                model.ProcessType,
                model.IsEventHeldOnSeparateDays,
                model.IsDateChanged,
                model.IsPlaceChanged
            ),
            cancellationToken
        );

        return Ok("Invoice creation request processed successfully");
    }

    [HttpPost("{linkedAccountId}"), AllowAnonymous]
    public async Task<ActionResult> CreateInvoiceForLinkedAccountAsync(
        [FromRoute] int linkedAccountId,
        CancellationToken cancellationToken
    )
    {
        await _mediator.Send(new CreateInvoiceForLinkedAccountCommand(linkedAccountId), cancellationToken);
        return Ok(new ApiResponse((int)HttpStatusCode.OK));
    }

    /// <summary>
    /// Finds the latest invoice of a request closed for an expired payment invoice (the one that can be renewed),
    /// searching by linked account request number or invoice number
    /// (the search by service request number is disabled for now).
    /// When the request has a valid (unpaid, not expired) invoice instead, its number is returned in
    /// ValidInvoiceNumber and nothing can be renewed. Returns no data when there is neither.
    /// </summary>
    [HttpGet("expired"), Authorize(Roles = UserRoles.Internal.ExtendInvoicesUser)]
    public async Task<IActionResult> GetExpiredInvoiceAsync(
        [FromQuery, Required] ExpiredInvoiceSearchBy searchBy,
        [FromQuery, Required] string value,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new GetExpiredInvoiceQuery(searchBy, value), cancellationToken);
        return Ok(new ApiResponse((int)HttpStatusCode.OK, data: result));
    }

    /// <summary>
    /// Renews an expired invoice: creates a new invoice with the same data, valid for 7 days,
    /// and returns the new invoice.
    /// </summary>
    [HttpPost("{invoiceId:int}/renew"), Authorize(Roles = UserRoles.Internal.ExtendInvoicesUser)]
    public async Task<IActionResult> RenewInvoiceAsync(
        [FromRoute, Required] int invoiceId,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new RenewInvoiceCommand(invoiceId), cancellationToken);
        return Ok(new ApiResponse((int)HttpStatusCode.OK, data: result));
    }
}
