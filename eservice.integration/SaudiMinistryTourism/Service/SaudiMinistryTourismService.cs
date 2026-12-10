using System.Net;
using System.Net.Http.Json;
using Core.SharedModels.Response;
using eservice.integration.SaudiMinistryCommerce.Configuration;
using eservice.integration.SaudiMinistryTourism.Models;
using Microsoft.Extensions.Options;

namespace eservice.integration.SaudiMinistryTourism.Service;

public class SaudiMinistryTourismService(
    IOptions<SaudiMinistryTourismConfiguration> saudiMinistryTourismConfigurationOptions,
    IHttpClientFactory httpClientFactory
) : ISaudiMinistryTourismService
{
    public const string NO_DATA_AVILABLE_FOR_ID = "NO_DATA_AVILABLE_FOR_ID";
    public const string INVALID_TOURISM_REGISTRY_NATIONAL_NUMBER = "INVALID_TOURISM_REGISTRY_NATIONAL_NUMBER";
    public const string TOURISM_REGISTRY_INTERNAL_SERVER_ERROR = "TOURISM_REGISTRY_INTERNAL_SERVER_ERROR";
    public const string TOURISM_LICENSE_EXPIRED = "TOURISM_LICENSE_EXPIRED";

    public async Task<ApiResponse<TouristAccommodationInfo>> FetchOrganizationInformationAsync(
        string unionNumber,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            using var httpClinet = httpClientFactory.CreateClient();
            httpClinet.DefaultRequestHeaders.Add(
                "YeFI-Message-Id",
                saudiMinistryTourismConfigurationOptions.Value.YeFIMessageId
            );

            var response = await httpClinet.GetAsync(
                $"{saudiMinistryTourismConfigurationOptions.Value.Endpoint}?commercialRecordNo={unionNumber}",
                cancellationToken
            );
            var TouristAccommodationInformations = await CreateAsync(response, cancellationToken);
            var targetTouristAccommodationInformation =
                TouristAccommodationInformations.Data.TouristAccommodationInformations.FirstOrDefault();

            if (targetTouristAccommodationInformation != null && LicenseActive(targetTouristAccommodationInformation))
                return ApiResponse<TouristAccommodationInfo>.Success(targetTouristAccommodationInformation);
            else
                return ApiResponse<TouristAccommodationInfo>.Fail(TOURISM_LICENSE_EXPIRED);
        }
        catch (Exception)
        {
            return ApiResponse<TouristAccommodationInfo>.Fail(TOURISM_REGISTRY_INTERNAL_SERVER_ERROR);
        }
    }

    async Task<ApiResponse<TouristAccommodationInfoItemMinistryTourismModel>> CreateAsync(
        HttpResponseMessage httpResponseMessage,
        CancellationToken cancellationToken = default
    )
    {
        return httpResponseMessage.StatusCode switch
        {
            HttpStatusCode.OK => ApiResponse<TouristAccommodationInfoItemMinistryTourismModel>.Success(
                await httpResponseMessage.Content.ReadFromJsonAsync<TouristAccommodationInfoItemMinistryTourismModel>()
            ),
            HttpStatusCode.BadRequest => ApiResponse<TouristAccommodationInfoItemMinistryTourismModel>.Fail(
                NO_DATA_AVILABLE_FOR_ID
            ),
            HttpStatusCode.NotFound => ApiResponse<TouristAccommodationInfoItemMinistryTourismModel>.Fail(
                TOURISM_REGISTRY_INTERNAL_SERVER_ERROR
            ),
        };
    }

    bool LicenseActive(TouristAccommodationInfo model)
    {
        bool isActive = model.LicenseStatus == "سارية";

        if (DateTime.TryParse(model.LicenseExpiryDate.GregorianDate, out var LicenseExpiryDate))
        {
            isActive &= DateTime.UtcNow.Date < LicenseExpiryDate.Date;
        }

        if (DateTime.TryParse(model.ClassificationExpiryDate.GregorianDate, out var ClassificationExpiryDate))
        {
            isActive &= DateTime.UtcNow.Date < ClassificationExpiryDate.Date;
        }

        return isActive;
    }
}
