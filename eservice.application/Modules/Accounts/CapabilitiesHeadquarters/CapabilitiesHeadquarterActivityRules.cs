using System.Net;
using core.Models.Accounts.CapabilitiesHeadquarters.WriteModels;
using Core.Exceptions;
using eservice.integration.SaudiMinistryCommerce.Service;
using Services.Error;

namespace services.Modules.Accounts.CapabilitiesHeadquarters;

/// <summary>
/// Commercial-register rules for hosting venues (المقرات المستضيفة).
/// A private venue may only be classified as "مراكز ومعارض ومؤتمرات" when its commercial register
/// (Ministry of Commerce) carries activity 823006 — تشغيل مراكز ومرافق المعارض والمؤتمرات.
/// </summary>
public static class CapabilitiesHeadquarterActivityRules
{
    /// <summary>MoC activity: تشغيل مراكز ومرافق المعارض والمؤتمرات.</summary>
    public const string ExhibitionCentersActivityId = "823006";

    /// <summary>EnumValue under EnumMain 17 (ملكية المنشأة): القطاع الخاص.</summary>
    public const int PrivateOwnershipId = 97;

    /// <summary>EnumValue under EnumMain 17 (ملكية المنشأة): القطاع الحكومي.</summary>
    public const int GovernmentalOwnershipId = 98;

    /// <summary>EnumMain id for منشأة دائمة (نوع المقر المستضيف).</summary>
    public const int PermanentTypeId = 9;

    /// <summary>EnumValue under EnumMain 9: مراكز ومعارض ومؤتمرات.</summary>
    public const int ExhibitionCentersCategoryId = 38;

    /// <summary>Error key SaudiMinistryCommerceService returns when the MoC call itself fails.</summary>
    private const string CommercialRegistryUnavailableKey = "COMMERCIAL_REGISTRY_INTERNAL_SERVER_ERROR";

    public static bool IsExhibitionCentersClassification(int? typeId, int? categoryId) =>
        typeId == PermanentTypeId && categoryId == ExhibitionCentersCategoryId;

    public static bool HasExhibitionCentersActivity(IEnumerable<string>? activityIds) =>
        activityIds?.Any(id => id?.Trim() == ExhibitionCentersActivityId) == true;

    /// <summary>
    /// Submit-time guard (create / update): re-checks the commercial register with MoC when a
    /// non-governmental venue is classified as "مراكز ومعارض ومؤتمرات".
    /// Throws COMMERCIAL_REGISTRY_SERVICE_UNAVAILABLE when MoC cannot be reached, the MoC error key
    /// when the register is no longer valid, and HOSTING_VENUE_EXHIBITION_CENTERS_ACTIVITY_NOT_REGISTERED
    /// when the register lacks activity 823006.
    /// </summary>
    public static async Task EnsureExhibitionCentersActivityAsync(
        ISaudiMinistryCommerceService saudiMinistryCommerceService,
        WriteCapabilitiesHeadquarterRegistrationDataModel? registration,
        CancellationToken cancellationToken
    )
    {
        if (
            registration is null
            || registration.FkOwnershipId == GovernmentalOwnershipId
            || !IsExhibitionCentersClassification(registration.FKTypeId, registration.FKCategoryId)
        )
            return;

        if (string.IsNullOrWhiteSpace(registration.UnionNumber))
        {
            // Private venues always carry a union number; only legacy rows without an ownership lack one.
            if (registration.FkOwnershipId == PrivateOwnershipId)
                throw ActivityNotRegistered();
            return;
        }

        var commercialResponse = await saudiMinistryCommerceService.FetchOrganizationInformationAsync(
            registration.UnionNumber.Trim(),
            cancellationToken
        );

        if (commercialResponse?.Data is null)
        {
            var messageKey = commercialResponse?.Error?.MessageKey;
            throw string.IsNullOrWhiteSpace(messageKey) || messageKey == CommercialRegistryUnavailableKey
                ? new BusinessValidationExceptionWiithStatusCode(
                    ErrorMessages.COMMERCIAL_REGISTRY_SERVICE_UNAVAILABLE,
                    HttpStatusCode.ServiceUnavailable
                )
                : new BusinessValidationExceptionWiithStatusCode(messageKey, HttpStatusCode.BadRequest);
        }

        if (!HasExhibitionCentersActivity(commercialResponse.Data.crActivities?.activityList?.Select(a => a.activityID)))
            throw ActivityNotRegistered();
    }

    private static BusinessValidationExceptionWiithStatusCode ActivityNotRegistered() =>
        new(ErrorMessages.HOSTING_VENUE_EXHIBITION_CENTERS_ACTIVITY_NOT_REGISTERED, HttpStatusCode.BadRequest);
}
