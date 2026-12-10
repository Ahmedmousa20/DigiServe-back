using Core.SharedModels.Response;
using eservice.integration.SaudiMinistryCommerce.Models;

namespace eservice.integration.SaudiMinistryCommerce.Service;

public interface ISaudiMinistryCommerceService
{
    Task<ApiResponse<SaudiMinistryCommerceModel>> FetchOrganizationInformationAsync(
        string crNationalNumber,
        CancellationToken cancellationToken = default
    );
}
