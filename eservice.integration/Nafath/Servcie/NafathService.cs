using System.Net.Http.Json;
using core.Extensions;
using eservice.integration.Nafath.Configuration;
using eservice.integration.Nafath.Models;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.Options;
using static core.Enum.Enum;

namespace eservice.integration.Nafath.Servcie;

public sealed class NafathService(
    IOptions<NafathConfiguration> nafathConfiguration,
    IHttpClientFactory httpClientFactory
) : INafathService
{
    public async Task<ResponseNafathSpRequestModel> SendCodeAsync(
        string nationalId,
        CancellationToken cancellationToken = default
    )
    {
        var nafathHttpClient = httpClientFactory.CreateClient(nameof(IntegrationHttpClient.Nafath));
        var request = new SendNafathSpRequestModel()
        {
            Action = nameof(NafathAction.SpRequest),
            Parameters = new SendNafathSpRequestParametersModel()
            {
                Id = nationalId,
                Service = nafathConfiguration.Value.Service,
            },
        };
        var response = await nafathHttpClient.PostAsJsonAsync(
            nafathConfiguration.Value.SpRequestRoute,
            request,
            cancellationToken
        );
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<ResponseNafathSpRequestModel>();

        if (result.random.HasValue())
        {
            return result;
        }
        var errorCode = SetMessage(result);
        throw new ValidationException(
            result.MessageKey,
            new List<ValidationFailure>() { new ValidationFailure() { ErrorMessage = errorCode.Message } }
        );
    }

    private string? ExtractNafathCode(string? code)
    {
        if (!code.HasValue())
            return string.Empty;
        var parts = code.Split('-', StringSplitOptions.RemoveEmptyEntries);
        return parts.Length == 2 ? parts[1] : code;
    }

    public (NafathErrorKeys Key, string Message) SetMessage(ResponseNafathSpRequestModel? response)
    {
        var code = ExtractNafathCode(response.Code);
        var errorCode = code switch
        {
            "B005" => (NafathErrorKeys.B005_AUTHORIZATION_FALIURE, "Authorization failure"),
            "B006" => (NafathErrorKeys.B006_DATA_NOT_AVAILABLE, "Data not available"),
            "B007" => (NafathErrorKeys.B007_INCORRECT_URL, "Incorrect URL"),
            "B008" => (NafathErrorKeys.B008_REQUEST_MODEL_IS_INVALID, "Request model is invalid"),
            "B014" => (NafathErrorKeys.B014_NAFATH_TRX_ID_NOT_CORRECT, "Nafath TRX ID not correct"),
            "B021" => (NafathErrorKeys.B021_NAFATH_TOO_MANY_HTTP_REQUESTS, "Too many HTTP requests"),
            "B027" => (NafathErrorKeys.B027_NAFATH_TRX_ID_HAS_EXPIRED, "Nafath TRX ID has expired"),
            "B100" => (NafathErrorKeys.B100_AFATH_THERE_IS_ACTIVE_TRX, "There is an active transaction"),
            "S109" => (NafathErrorKeys.S109_HTTP_TIMEOUT, "HTTP timeout"),
            "S999" => (NafathErrorKeys.S999_UNKNOWN_SERVER_ERROR, "Unknown server error"),
            _ => (NafathErrorKeys.UNKNOWN, "Unknown Nafath error"),
        };
        response.MessageKey = errorCode.Item1.ToString();
        response.Message = errorCode.Item2;
        return errorCode;
    }
}

public enum NafathErrorKeys
{
    B005_AUTHORIZATION_FALIURE = 005,
    B006_DATA_NOT_AVAILABLE = 006,
    B007_INCORRECT_URL = 007,
    B008_REQUEST_MODEL_IS_INVALID = 008,
    B014_NAFATH_TRX_ID_NOT_CORRECT = 014,
    B021_NAFATH_TOO_MANY_HTTP_REQUESTS = 021,
    B027_NAFATH_TRX_ID_HAS_EXPIRED = 027,
    B100_AFATH_THERE_IS_ACTIVE_TRX = 100,
    S109_HTTP_TIMEOUT = 109,
    S999_UNKNOWN_SERVER_ERROR = 999,
    UNKNOWN,
}
