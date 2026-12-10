using Core.SharedModels.Response;
using eservice.integration.SaudiMinistryTourism.Service;
using MediatR;

namespace services.Modules.Accounts.LinkedAccounts.Queries.FetchTourismBasicData;

internal sealed class FetchTourismBasicDataHandler(ISaudiMinistryTourismService saudiMinistryTourismService)
    : IRequestHandler<FetchTourismBasicDataQuery, ApiResponse<FetchTourismBasicDataResult>>
{
    public async Task<ApiResponse<FetchTourismBasicDataResult>> Handle(
        FetchTourismBasicDataQuery request,
        CancellationToken cancellationToken
    )
    {
        ApiResponse<eservice.integration.SaudiMinistryTourism.Models.TouristAccommodationInfo>? response =
            await saudiMinistryTourismService.FetchOrganizationInformationAsync(request.UnionNumber, cancellationToken);
        return ApiResponse<FetchTourismBasicDataResult>.Success(
            new FetchTourismBasicDataResult()
            {
                AnnualConfirmationDate = response.Data.LicenseExpiryDate.GregorianDate,
                StartLicanceDate = response.Data.LicenseIssueDate.GregorianDate,
                ClassificationName = response.Data.ClassificationName,
            }
        );
    }
}
