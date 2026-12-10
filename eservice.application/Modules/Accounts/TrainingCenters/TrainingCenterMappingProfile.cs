using AutoMapper;
using core.Entities.Accounts.TrainingCenters;
using core.Models.Accounts.Profiles;
using core.Models.Accounts.TrainingCenters.ReadModels;
using core.Models.Accounts.TrainingCenters.WriteModels;

namespace services.Modules.Accounts.TrainingCenters;

public sealed class TrainingCenterMappingProfile : Profile
{
    public TrainingCenterMappingProfile()
    {
        CreateMap<WriteTrainingCenterDataModel, TrainingCenter>()
            .AfterMap(
                (src, dest, ctx) =>
                {
                    if (src.AcceptanceDataModel is not null)
                        ctx.Mapper.Map(src.AcceptanceDataModel, dest);

                    if (src.LocationDataModel is not null)
                        ctx.Mapper.Map(src.LocationDataModel, dest);

                    if (src.VerifyDataModel is not null)
                        ctx.Mapper.Map(src.VerifyDataModel, dest);

                    if (src.AccountDataModel is not null)
                        ctx.Mapper.Map(src.AccountDataModel, dest);

                    if (src.RegistrationDataModel is not null)
                        ctx.Mapper.Map(src.RegistrationDataModel, dest);
                }
            );

        CreateMap<WriteTrainingCenterRegistrationDataModel, TrainingCenter>();
        CreateMap<WriteTrainingCenterLocationDataModel, TrainingCenter>();
        CreateMap<WriteTrainingCenterAccountDataModel, TrainingCenter>();
        CreateMap<WriteTrainingCenterVerifyDataModel, TrainingCenter>();
        CreateMap<WriteTrainingCenterAcceptanceModel, TrainingCenter>();
        CreateMap<TrainingCenter, ReadTrainingCenterModel>();

        CreateMap<TrainingCenter, AddressData>()
            .ForMember(d => d.BuildingNumber, o => o.MapFrom(s => s.BuildingNumber))
            .ForMember(d => d.Street, o => o.MapFrom(s => s.Street))
            .ForMember(d => d.RegionName, o => o.MapFrom(s => s.District))
            .ForMember(d => d.RegionNameAr, o => o.MapFrom(s => s.District))
            .ForMember(d => d.PostNumber, o => o.MapFrom(s => s.PostalCode))
            .ForMember(d => d.City, o => o.MapFrom(s => s.City != null ? s.City : null))
            .ForMember(d => d.CityAr, o => o.MapFrom(s => s.City != null ? s.City : null));

        CreateMap<TrainingCenter, TrainingCenterMainData>()
            .ForMember(d => d.TrainingCenterUnionNumber, o => o.MapFrom(s => s.UnionNumber))
            .ForMember(d => d.TrainingCenterActivityCommercialType, o => o.MapFrom(s => s.CommercialActivityType))
            .ForMember(d => d.TrainingCenterActivityCommercialTypeAr, o => o.MapFrom(s => s.CommercialActivityType))
            .ForMember(d => d.TrainingCenterName, o => o.MapFrom(s => s.AssociationName))
            .ForMember(d => d.TrainingCenterNameAr, o => o.MapFrom(s => s.AssociationName))
            .ForMember(d => d.TrainingCenterSourceCommercialName, o => o.MapFrom(s => s.SourceOfCommercialLicense))
            .ForMember(d => d.TrainingCenterStartLicanceDate, o => o.MapFrom(s => s.RegistryStartDate))
            .ForMember(d => d.TrainingCenterAnnualConfirmationDate, o => o.MapFrom(s => s.RegistryEndDate))
            .ForMember(d => d.TrainingCenterPhoneNumber, o => o.MapFrom(s => s.CreationUser.PhoneNumber))
            .ForMember(d => d.TrainingCenterType, o => o.MapFrom(s => s.AssociationType))
            .ForMember(d => d.TrainingCentereTypeAr, o => o.MapFrom(s => s.AssociationType))
            .ForMember(d => d.TrainingCenterOwnerName, o => o.MapFrom(s => s.OwnerOrExecutiveManagerName))
            .ForMember(d => d.TrainingCenterSSN, o => o.MapFrom(s => s.IdentityNumber))
            .ForMember(d => d.TrainingCenterPublicName, o => o.MapFrom(s => s.PromotionalName))
            .ForMember(d => d.TrainingCenterLicanceCountryNumber, o => o.MapFrom(s => s.BaladyLicenseNumber))
            .ForMember(d => d.TrainingCenterWebsiteUrl, o => o.MapFrom(s => s.WebsiteUrl))
            .ForMember(d => d.TrainingCenterEmail, o => o.MapFrom(s => s.Email))
            .ForMember(d => d.TrainingCenterRulesAcceptance, o => o.MapFrom(s => s.RulesAndConditionsAcceptance))
            .ForMember(d => d.LicenseNumber, o => o.MapFrom(s => s.LicenseNumber))
            .ForMember(d => d.LicenseAttachmentDocId, o => o.MapFrom(s => s.LicenseAttachmentDocId));
    }
}
