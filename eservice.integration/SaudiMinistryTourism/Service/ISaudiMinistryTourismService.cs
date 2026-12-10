using Core.SharedModels.Response;
using eservice.integration.SaudiMinistryTourism.Models;

namespace eservice.integration.SaudiMinistryTourism.Service;

public interface ISaudiMinistryTourismService
{
    Task<ApiResponse<TouristAccommodationInfo>> FetchOrganizationInformationAsync(
        string unionNumber,
        CancellationToken cancellationToken = default
    );
}
