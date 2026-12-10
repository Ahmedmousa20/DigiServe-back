using AutoMapper;
using core.Models.Payments;
using Core.SharedModels.Response;
using infra.Repository.Modules.Orders;
using infra.Repository.Modules.Payments;
using infra.Repository.Modules.Services.ApplicationRequests;
using MediatR;
using services.Modules.Payments.Invoices.Commands.PayForApplicationInboxRequest;
using services.Modules.Payments.Invoices.Commands.PayForLinkedAccount;
using Services.Error;

public class ResolveInvoicePaymentHandler : IRequestHandler<ResolveInvoicePaymentCommand, ApiResponse<InvoiceModel>>
{
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly IApplicationInboxRequestRepository _inboxRepository;
    private readonly ILinkedAccountRepository _linkedRepository;
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;

    public ResolveInvoicePaymentHandler(
        IInvoiceRepository invoiceRepository,
        IApplicationInboxRequestRepository inboxRepository,
        ILinkedAccountRepository linkedRepository,
        IMediator mediator,
            IMapper mapper
    )
    {
        _invoiceRepository = invoiceRepository;
        _inboxRepository = inboxRepository;
        _linkedRepository = linkedRepository;
        _mediator = mediator;
        _mapper = mapper;
    }

    public async Task<ApiResponse<InvoiceModel>> Handle(
        ResolveInvoicePaymentCommand request,
        CancellationToken cancellationToken
    )
    {
        var invoice = await _invoiceRepository.GetByBillNoAsync(request.Model.RequestId, cancellationToken);

        if (invoice == null)
            return ApiResponse<InvoiceModel>.Fail("Invoice not linked to Inbox or Account");

        if (invoice.IsPaid)
        {
            return new() { Data = _mapper.Map<InvoiceModel>(invoice) };
        }

        var latestInvoice = await _invoiceRepository.GetLastInvoiceByRequestIdAsync(
            invoice.FKRequestId,
            cancellationToken
        );

        if (!invoice.CanBePaid(DateTime.UtcNow, latestInvoice?.Id))
        {
            return ApiResponse<InvoiceModel>.Fail(
                ErrorMessages.INVOICE_NOT_CREATED_OR_EXPIRED_OR_PAIED_ONCE
            );
        }

        var inbox = await _inboxRepository.FindByConditionAsync(
            x => x.RequestNumber == invoice.FKRequestId,
            cancellationToken
        );

        if (inbox != null)
        {
            return await _mediator.Send(
                new PayInvoiceForApplicationInboxRequestCommand(request.Model),
                cancellationToken
            );
        }

        var linked = await _linkedRepository.FindByConditionAsync(
            x => x.RequestId == invoice.FKRequestId,
            cancellationToken
        );

        if (linked != null)
        {
            return await _mediator.Send(
                new PayForLinkedAccountCommand(request.Model),
                cancellationToken
            );
        }

        return ApiResponse<InvoiceModel>.Fail("Invoice not linked to Inbox or Account");
    }
}
