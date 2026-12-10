using core.Models.Accounts.CapabilitiesHeadquarters.ReadModels;
using Core.SharedModels.Response;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters;
using infra.Repository.Modules.Authentication.UserProfile;
using MediatR;
using Services.Error;

namespace services.Modules.Accounts.CapabilitiesHeadquarters.Queries.GetProfileById;

internal sealed class GetCapabilitiesHeadquarterProfileByIdHandler(
    ICapabilitiesHeadquarterRepository capabilitiesHeadquarterRepository,
    IUserProfileRepository userProfileRepository
) : IRequestHandler<GetCapabilitiesHeadquarterProfileByIdQuery, ApiResponse<ReadCapabilitiesHeadquarterAccountDetailsModel>>
{
    public async Task<ApiResponse<ReadCapabilitiesHeadquarterAccountDetailsModel>> Handle(
        GetCapabilitiesHeadquarterProfileByIdQuery request,
        CancellationToken cancellationToken
    )
    {
        var headquarter =
            await capabilitiesHeadquarterRepository.GetByIdWithDetailsAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException(ErrorMessages.HEADQUARTER_NOT_FOUND);

        // بيانات الحساب تُجلب من AspNetUserProfiles عن طريق الحساب المرتبط بالمقر
        var userProfile = (
            await userProfileRepository.FindByConditionAsync(x =>
                x.Id == headquarter.LinkedAccount.UserProfileId
            )
        ).FirstOrDefault();

        var model = new ReadCapabilitiesHeadquarterAccountDetailsModel
        {
            HeaderData = new CapabilitiesHeadquarterHeaderDataModel
            {
                NameAr = userProfile?.FullNameAr,
                NameEn = userProfile?.FullNameEn,
                NationalId = userProfile?.NationalId,
                PhoneNumber = userProfile?.PhoneNumber ?? userProfile?.Phone,
                Email = userProfile?.Email,
                // TODO
                // الموقع اللإلكتروني لا يوجد له مصدر حاليا
                WebsiteUrl = string.Empty,
            },
            MainData = new CapabilitiesHeadquarterMainDataModel
            {
                //TODO
                // العنوان الوطني المختصر لا يوجد له مصدر حاليا
                ShortAddress = string.Empty,
                CityNameAr = headquarter.City?.SubLookupAr,
                CityNameEn = headquarter.City?.SubLookupEn,
                District = headquarter.Destrict,
                Street = headquarter.Street,
                BuildingNumber = headquarter.BuildingNumber,
                PostalCode = headquarter.PostalCode,
                TouristLicenseNumber = headquarter.TouristLicenseNumber,
            },
        };

        return new() { Data = model };
    }
}
