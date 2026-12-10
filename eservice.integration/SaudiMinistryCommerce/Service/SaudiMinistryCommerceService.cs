using System.Net;
using System.Net.Http.Json;
using Core.SharedModels.Response;
using eservice.integration.SaudiMinistryCommerce.Configuration;
using eservice.integration.SaudiMinistryCommerce.Models;
using Microsoft.Extensions.Options;
using static core.Enum.Enum;

namespace eservice.integration.SaudiMinistryCommerce.Service;

public class SaudiMinistryCommerceService(
    IOptions<SaudiMinistryCommerceConfiguration> configuration,
    IHttpClientFactory httpClientFactory
) : ISaudiMinistryCommerceService
{
    public const string NO_DATA_AVILABLE_FOR_ID = "NO_DATA_AVILABLE_FOR_ID";
    public const string INVALID_COMMERCIAL_REGISTRY_NATIONAL_NUMBER = "INVALID_COMMERCIAL_REGISTRY_NATIONAL_NUMBER";
    public const string INACTIVE_COMMERCIAL_REGISTRY_LICENSE = "INACTIVE_COMMERCIAL_REGISTRY_LICENSE";

    public async Task<ApiResponse<SaudiMinistryCommerceModel>> FetchOrganizationInformationAsync(
        string crNationalNumber,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            using var httpClinet = httpClientFactory.CreateClient();
            httpClinet.DefaultRequestHeaders.Add("YeFI-Message-Id", configuration.Value.YeFIMessageId);
            httpClinet.DefaultRequestHeaders.Add("Custom-CRNationalNumber", crNationalNumber);

            var response = await httpClinet.GetAsync(
                $"{configuration.Value.Endpoint}?unionNumber={crNationalNumber}",
                cancellationToken
            );
            return await CreateAsync(response, cancellationToken);
        }
        catch (Exception)
        {
            return ApiResponse<SaudiMinistryCommerceModel>.Fail("COMMERCIAL_REGISTRY_INTERNAL_SERVER_ERROR");
        }
    }

    async Task<ApiResponse<SaudiMinistryCommerceModel>> CreateAsync(
        HttpResponseMessage httpResponseMessage,
        CancellationToken cancellationToken = default
    )
    {
        SaudiMinistryCommerceModel model = null;
        if (httpResponseMessage.StatusCode == HttpStatusCode.OK)
            model = await httpResponseMessage.Content.ReadFromJsonAsync<SaudiMinistryCommerceModel>();

        return httpResponseMessage.StatusCode switch
        {
            HttpStatusCode.OK => model.crBasicInfo.crStatus.crStatusID == (int)CommercialStatus.Active
                ? ApiResponse<SaudiMinistryCommerceModel>.Success(model)
                : ApiResponse<SaudiMinistryCommerceModel>.Fail("INACTIVE_COMMERCIAL_REGISTRY_LICENSE"),
            HttpStatusCode.BadRequest => ApiResponse<SaudiMinistryCommerceModel>.Fail("NO_DATA_AVILABLE_FOR_ID"),
            HttpStatusCode.NotFound => ApiResponse<SaudiMinistryCommerceModel>.Fail(
                "INVALID_COMMERCIAL_REGISTRY_NATIONAL_NUMBER"
            ),
        };
    }
}
