using Core.SharedModels.Response;
using eservice.integration.Sadad.Tahseel.Models;

namespace eservice.integration.Sadad.Tahseel.Service;

public interface ITahseelPaymentGateway
{
    Task<ApiResponse<CreateInvoiceResponseModel>> SendInvoiceAsync(
        SendInvoiceTahseelRequestModel model,
        CancellationToken cancellationToken = default
    );
}
