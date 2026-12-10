using System.Text;
using System.Text.Json;
using core.Resilience.Tahseel;
using Core.SharedModels.Response;
using eservice.integration.Sadad.Tahseel.Configuration;
using eservice.integration.Sadad.Tahseel.Models;
using Microsoft.Extensions.Options;

namespace eservice.integration.Sadad.Tahseel.Service;

internal sealed class TahseelPaymentGateway(
    IOptions<TahseelConfiguration> tahseelConfigurationOptions,
    IHttpClientFactory httpClientFactory,
    ITahseelResiliencePolicy tahseelResiliencePolicy
) : ITahseelPaymentGateway
{
    public async Task<ApiResponse<CreateInvoiceResponseModel>> SendInvoiceAsync(
        SendInvoiceTahseelRequestModel model,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            var tahseelRetryPolicy = tahseelResiliencePolicy.GetAsyncRetryPolicy<Exception>(
                tahseelConfigurationOptions.Value.RetryCount
            );

            return await tahseelRetryPolicy.ExecuteAsync(() => CallTahseelApiAsync(model, cancellationToken));
        }
        catch (Exception ex)
        {
            await LogExceptionAsync(ex, model.SadadAccount, model.Amount);

            return ApiResponse<CreateInvoiceResponseModel>.Fail("CREATE_INVOICE_SERVER_ERROR");
        }
    }

    private async Task<ApiResponse<CreateInvoiceResponseModel>> CallTahseelApiAsync(
        SendInvoiceTahseelRequestModel model,
        CancellationToken cancellationToken = default
    )
    {
        var request = new
        {
            Ammount = model.Amount,
            DisplayLabelAr = model.RequestNumber,
            DisplayLabelEn = model.RequestNumber,
            BillDesc = model.RequestNumber,
            BillAcct = model.SadadAccount,
            BillAction = "I",
            ExpDt = DateTime.Now.AddDays(7).ToString("yyyy-MM-ddTHH:mm:ss"),
            DueDt = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss"),

            BenInfo = new { BenPOI = new { POINum = model.NationalId, POIType = "NAT" }, BenName = "SCEGA" },

            RevenueEntryList = new
            {
                RevenueEntryInfo = new[]
                {
                    new
                    {
                        BenAgencyId = "030008000000000000",
                        GFSCode = "1422112",
                        Amt = model.Amount,
                    },
                },
            },
        };
        var httpClient = httpClientFactory.CreateClient();

        var url = tahseelConfigurationOptions.Value.Endpoint;

        var requestJson = JsonSerializer.Serialize(request);

        var bytes = Encoding.UTF8.GetBytes(requestJson);

        using var content = new ByteArrayContent(bytes);

        content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");

        content.Headers.ContentLength = bytes.Length; // 🔥 مهم لبعض gateways

        var response = await httpClient.PostAsync(url, content, cancellationToken);

        response.EnsureSuccessStatusCode();

        var responseContent = await response.Content.ReadAsStringAsync();

        // 🔥 LOG EVERYTHING (IIS FRIENDLY)
        await File.AppendAllTextAsync(
            @"C:\Logs\CreateInvoice.log",
            $"""
            ================================
            DATE: {DateTime.Now}

            URL:
            {url}

            STATUS CODE:
            {response.StatusCode}

            REQUEST:
            {requestJson}

            RESPONSE:
            {responseContent}

            ================================
            """
        );

        // ❗ IMPORTANT: DON'T hide real errors
        if (!response.IsSuccessStatusCode)
        {
            return ApiResponse<CreateInvoiceResponseModel>.Fail($"HTTP_ERROR_{(int)response.StatusCode}");
        }

        return await CreateAsync(responseContent);

        // return "Success";
    }

    private async Task LogExceptionAsync(Exception exception, string invoiceNumber, double Amount)
    {
        await File.AppendAllTextAsync(
            @"C:\Logs\CreateInvoice_Error.log",
            $"""
            ================================
            DATE: {DateTime.Now}

            AMOUNT:
            {Amount}

            INVOICE NUMBER:
            {invoiceNumber}

            ERROR:
            {exception}

            ================================
            """
        );
    }

    private async Task<ApiResponse<CreateInvoiceResponseModel>> CreateAsync(string responseContent)
    {
        var result = JsonSerializer.Deserialize<CreateInvoiceResponseModel>(
            responseContent,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );

        if (result?.ResponseHeader?.StatusField?.StatusCodeField == "I000000")
        {
            return ApiResponse<CreateInvoiceResponseModel>.Success(result);
        }

        return ApiResponse<CreateInvoiceResponseModel>.Fail(
            result?.ResponseHeader?.StatusField?.StatusDescField ?? "CREATE_INVOICE_ERROR"
        );
    }
}

public class CreateInvoiceResponseModel
{
    public ResponseBodyModel ResponseBody { get; set; }
    public ResponseHeaderModel ResponseHeader { get; set; }
}

public class ResponseBodyModel
{
    public string? BillIBANField { get; set; }
}

public class ResponseHeaderModel
{
    public string? MsgRecDtField { get; set; }
    public string? RqUIDField { get; set; }
    public string? SPRefNumField { get; set; }
    public StatusFieldModel StatusField { get; set; }
}

public class StatusFieldModel
{
    public string StatusCodeField { get; set; }
    public string StatusDescField { get; set; }
}
