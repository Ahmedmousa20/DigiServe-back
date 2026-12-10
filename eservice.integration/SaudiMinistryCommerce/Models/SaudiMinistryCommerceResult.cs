using Core.Models.Auth;
using core.Models.Orders;

namespace eservice.integration.SaudiMinistryCommerce.Models;

public class SaudiMinistryCommerceModel
{
    public YefiResponseHeaderSaudiMinistryCommerceModel yefiResponseHeader { get; set; }
    public CrBasicInfoSaudiMinistryCommerceModel crBasicInfo { get; set; }
    public CrActivitiesSaudiMinistryCommerceModel crActivities { get; set; }
    public ContactInformationSaudiMinistryCommerceModel contactInformation { get; set; }

    public CompanyModel MapToLinkedAccountModel(ApplicationUser user)
    {
        return new()
        {
            SSN = user.UserName,
            UnionNumber = crBasicInfo.crNationalNumber,
            RegionName = crBasicInfo.headquarterCity.headquarterCityNameEn,
            RegionNameAr = crBasicInfo.headquarterCity.headquarterCityNameAr,
            Email = contactInformation.email,
            PhoneNumber = contactInformation.phoneNo,
            Name = crBasicInfo.entityFullNameEn,
            NameAr = crBasicInfo.entityFullNameAr,
            CompanyType = crBasicInfo.entityType.entityTypeDescAr,
            CompanyTypeAr = crBasicInfo.entityType.entityTypeDescAr,
            StartLicanceDate = DateTime.Parse(crBasicInfo.crIssueDate.crIssueDateGregorian),
            AnnualConfirmationDate = DateTime.Parse(crBasicInfo.crConfirmDate.crConfirmDateGregorian),
            City = crBasicInfo.headquarterCity.headquarterCityNameEn,
            CityAr = crBasicInfo.headquarterCity.headquarterCityNameAr,
            IsEmailVerified = false,
            LicanceStatus = crBasicInfo.crStatus.crStatusDescEn,
            LicanceStatusAr = crBasicInfo.crStatus.crStatusDescEn,
            ActivityCommercialType = crActivities.activitiesType.activitiesTypeDescriptionEn,
            ActivityCommercialTypeAr = crActivities.activitiesType.activitiesTypeDescriptionAr,
        };
    }
}
