using core.Entities.Accounts;
using core.Entities.Accounts.CapabilitiesHeadquarters;
using core.Entities.Accounts.CapabilitiesHeadquarters.Halls;
using core.Entities.Accounts.CharitableOrganizations;
using core.Entities.Accounts.Comapanies;
using core.Entities.Accounts.Governmentals;
using core.Entities.Accounts.ProfessionalScientificHealthAssociations;
using core.Entities.Accounts.Speakers;
using Core.Entities.Admin.Lookup;
using Core.Entities.Admin.Setting;
using core.Entities.Auth;
using Core.Entities.Auth;
using core.Entities.EconomicClassification;
using core.Entities.Lookup;
using core.Entities.Master;
using core.Entities.NoteTemplate;
using core.Entities.Payments;
using core.Entities.ReplyMessage;
using core.Entities.services;
using core.Entities.Services;
using core.Entities.Services.CancellationRequest;
using core.Entities.Services.Exhibition.Awarenesses.New;
using core.Entities.Services.Exhibition.Commercials.Modification;
using core.Entities.Services.Exhibition.Commercials.New;
using core.Entities.Services.Exhibition.Consumptives.Modification;
using core.Entities.Services.Exhibition.Consumptives.New;
using core.Entities.Services.Exhibition.Informatives.Modification;
using core.Entities.Services.Exhibition.Informatives.New;
using core.Entities.Services.Meetings;
using core.Entities.Services.Meetings.Gatherings.Modification;
using core.Entities.Services.Meetings.Gatherings.New;
using core.Entities.Services.Meetings.Internships.Modification;
using core.Entities.Services.Meetings.Internships.New;
using core.Entities.Services.Meetings.Lecture.Modification;
using core.Entities.Services.Meetings.Lecture.New;
using core.Entities.Services.Meetings.Workshops;
using core.Entities.Services.Meetings.Workshops.Modification;
using core.Entities.Services.Meetings.Workshops.New;
using core.Entities.Services.Summit;
using core.Entities.Services.Summit.AccompanyingCommercials.Modification;
using core.Entities.Services.Summit.AccompanyingCommercials.New;
using core.Entities.Services.Summit.AccompanyingConsumptives.Modification;
using core.Entities.Services.Summit.AccompanyingConsumptives.New;
using core.Entities.Services.Summit.Conferences.Modification;
using core.Entities.Services.Summit.Conferences.New;
using core.Entities.Services.Summit.Forums.Modification;
using core.Entities.Services.Summit.Forums.New;
using core.Entities.Services.Summit.Seminars.Modification;
using core.Entities.Services.Summit.Seminars.New;
using core.Entities.Services.VisaAttestationsRequests;
using core.Entities.Setting;
using Core.Entities.Setting;
using core.Entities.Setting.Links;
using core.Entities.Setting.SurveyDetails;
using core.Entities.Setting.SurveyTable;
using core.Models.Accounts.CapabilitiesHeadquarters.Halls;
using core.Models.Accounts.CapabilitiesHeadquarters.ReadModels;
using core.Models.Accounts.CapabilitiesHeadquarters.WriteModels;
using core.Models.Accounts.CharitableOrganizations.ReadModels;
using core.Models.Accounts.CharitableOrganizations.WriteModels;
using core.Models.Accounts.Companies;
using core.Models.Accounts.Governmentals;
using core.Models.Accounts.ProfessionalScientificHealthAssociations.ReadModels;
using core.Models.Accounts.ProfessionalScientificHealthAssociations.WriteModels;
using core.Models.Accounts.Profiles;
using core.Models.Accounts.Speakers.ReadModels;
using core.Models.Accounts.Speakers.WriteModels;
using core.Models.Admin.Lookup;
using Core.Models.Admin.Lookup;
using core.Models.Admin.Master;
using Core.Models.Admin.Master;
using core.Models.Auth;
using Core.Models.Auth;
using Core.Models.Auth.Register;
using core.Models.EconomicClassification;
using core.Models.EditServices.Exhibition.EditedInformative;
using core.Models.EditServices.Exhibition.LicensingOfficerEditRequest;
using Core.Models.Generic;
using core.Models.Login;
using Core.Models.Login;
using core.Models.NoteTemplate;
using core.Models.Orders;
using core.Models.Payments;
using core.Models.ReplyMessages;
using core.Models.services;
using core.Models.Services;
using core.Models.Services.Cancellation.ReadModels;
using core.Models.Services.EventsReports.ReadModels;
using core.Models.Services.EventsReports.WriteModels;
using core.Models.services.Exhibition;
using core.Models.Services.Exhibition.Awarenesses;
using core.Models.Services.Exhibition.Awarenesses.New.Steps;
using core.Models.Services.Exhibition.Commercials;
using core.Models.Services.Exhibition.Commercials.Modification;
using core.Models.Services.Exhibition.Commercials.New.ReadModels;
using core.Models.Services.Exhibition.Commercials.New.WriteModels;
using core.Models.Services.Exhibition.Commercials.New.WriteModels.Steps;
using core.Models.Services.Exhibition.Consumptives.Modification;
using core.Models.Services.Exhibition.Consumptives.New;
using core.Models.Services.Exhibition.Consumptives.New.WriteModels;
using core.Models.Services.Exhibition.Consumptives.New.WriteModels.Steps;
using core.Models.services.Exhibition.Informatives;
using core.Models.Services.Exhibition.Informatives;
using core.Models.Services.Exhibition.Informatives.Modification;
using core.Models.Services.Exhibition.Informatives.New.ReadModels;
using core.Models.Services.Exhibition.Informatives.New.WriteModels;
using core.Models.Services.Exhibition.Informatives.New.WriteModels.Steps;
using core.Models.services.Exhibition.Informatives.Steps;
using core.Models.Services.Exhibition.Modification;
using core.Models.Services.Exhibition.Summits.New.WriteModels.Steps;
using core.Models.Services.Meetings;
using core.Models.Services.Meetings.Gatherings.Modification.ReadModels;
using core.Models.Services.Meetings.Gatherings.Modification.WriteModels;
using core.Models.Services.Meetings.Gatherings.New.ReadModels;
using core.Models.Services.Meetings.Gatherings.New.WriteModels;
using core.Models.Services.Meetings.Internships.Modification.ReadModels;
using core.Models.Services.Meetings.Internships.Modification.WriteModels;
using core.Models.Services.Meetings.Internships.New.ReadModels;
using core.Models.services.Meetings.Internships.New.WriteModels;
using core.Models.Services.Meetings.Internships.New.WriteModels;
using core.Models.Services.Meetings.Lectures.Modification.ReadModels;
using core.Models.Services.Meetings.Lectures.Modification.WriteModels;
using core.Models.services.Meetings.Lectures.New.ReadModels;
using core.Models.Services.Meetings.Lectures.New.ReadModels;
using core.Models.services.Meetings.Lectures.New.WriteModels;
using core.Models.Services.Meetings.Modification.ReadModels;
using core.Models.Services.Meetings.Modification.WriteModels;
using core.Models.services.Meetings.New.ReadModels;
using core.Models.Services.Meetings.New.ReadModels;
using core.Models.services.Meetings.New.WriteModels;
using core.Models.Services.Meetings.New.WriteModels;
using core.Models.Services.Meetings.New.WriteModels.Internal;
using core.Models.Services.Meetings.Workshops.Modification.ReadModels;
using core.Models.Services.Meetings.Workshops.Modification.WriteModels;
using core.Models.services.Meetings.Workshops.New.ReadModels;
using core.Models.Services.Meetings.Workshops.New.ReadModels;
using core.Models.services.Meetings.Workshops.New.WriteModels;
using core.Models.Services.RequestActionLogs;
using core.Models.services.Summit;
using core.Models.Services.Summit;
using core.Models.Services.Summit.AccompanyingCommercial;
using core.Models.Services.Summit.AccompanyingCommercial.New.Steps;
using core.Models.Services.Summit.AccompanyingCommercials.Modification;
using core.Models.Services.Summit.AccompanyingConsumptive.New.Steps;
using core.Models.Services.Summit.AccompanyingConsumptives;
using core.Models.Services.Summit.AccompanyingConsumptives.Modification;
using core.Models.Services.Summit.Conference.New.Steps;
using core.Models.Services.Summit.Conferences;
using core.Models.Services.Summit.Conferences.Modification;
using core.Models.Services.Summit.Forum.New.Steps;
using core.Models.Services.Summit.Forums;
using core.Models.Services.Summit.Forums.Modification;
using core.Models.services.Summit.Modification;
using core.Models.Services.Summit.Modification;
using core.Models.Services.Summit.Seminar.New.Steps;
using core.Models.Services.Summit.Seminars.Modification;
using core.Models.Services.Summit.Seminars.New.Steps;
using core.Models.Services.Summit.Steps;
using core.Models.Services.VisaAttestation.ReadModels;
using core.Models.Services.VisaAttestation.WriteModels;
using core.Models.Setting;
using Core.Models.Setting;
using core.Models.Setting.SurveyDetails;
using Microsoft.AspNetCore.Identity;

namespace Services.Mapping;

public class MappingProfile : AutoMapper.Profile
{
    public MappingProfile()
    {
        #region Auth
        CreateMap<ApplicationRole, IdentityRole>();
        CreateMap<ApplicationUser, UserModel>();
        CreateMap<RegisterModel, ApplicationUser>();
        CreateMap<RoleModel, ApplicationRole>().ReverseMap();
        CreateMap<ApplicationUser, applicationUserModel>().ReverseMap();
        CreateMap<InternalUserProfile, InternalUserProfileModel>().ReverseMap();
        CreateMap<UserProfile, InternalUserProfileModel>().ReverseMap();
        // Update payload -> tracked profile. FkUserId is ignored so an edit can never repoint
        // the profile at another account; the audit columns are set by the handler.
        CreateMap<UpdateInternalUserProfileModel, UserProfile>()
            .ForMember(d => d.FkUserId, o => o.Ignore());

        // Update payload -> identity account. IsActive is the only member the two share, so an
        // edit cannot reach the credentials columns.
        CreateMap<UpdateInternalUserProfileModel, ApplicationUser>();

        // Identity account -> read model, used to overlay the columns the listing reads from
        // the account rather than from the profile.
        CreateMap<ApplicationUser, InternalUserProfileModel>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.FkUserId, o => o.MapFrom(s => s.Id));
        CreateMap<NafathCredential, NafathCredentialModel>().ReverseMap();
        #endregion

        #region Orders
        CreateMap<UpdateLinkedAccountModel, Company>().ReverseMap();
        CreateMap<RegisterLinkedAccountModel, Company>().ReverseMap();
        CreateMap<LinkedAccount, LinkedAccountModel>()
            .ForMember(dest => dest.EntityType, opt => opt.MapFrom(src => src.EntityType))
            .ReverseMap();
        CreateMap<LinkedAccount, LinkedAccountExternalUsers>().ReverseMap();

        #endregion

        #region EconomicClassifications
        CreateMap<EconomicSectionModel, EconomicSection>().ReverseMap();
        #endregion

        #region Lookups
        CreateMap<NationalityModel, Nationality>().ReverseMap();

        CreateMap<StatusModel, Status>().ReverseMap();

        CreateMap<CountryModel, Country>().ReverseMap();

        CreateMap<CityModel, City>().ReverseMap();

        CreateMap<RegionModel, Region>().ReverseMap();

        CreateMap<RoleActionDefaultModel, RoleActionDefault>().ReverseMap();

        CreateMap<EventTypeModel, EventType>().ReverseMap();
        CreateMap<MessageTypeModel, MessageType>().ReverseMap();

        CreateMap<BaseLookupModel, City>().ReverseMap();
        CreateMap<BaseLookupModel, Region>().ReverseMap();
        CreateMap<BaseLookupModel, Status>().ReverseMap();

        CreateMap<LookUp, LookupModel>().ReverseMap();
        CreateMap<SubLookupModel, SubLookup>().ReverseMap();
        CreateMap<LookupType, LookupTypeModel>().ReverseMap();
        CreateMap<BaseLookupModel, LookUp>()
            .ForMember(dest => dest.LookupAr, opt => opt.MapFrom(src => src.NameAr))
            .ForMember(dest => dest.LookupEn, opt => opt.MapFrom(src => src.NameEn))
            .ReverseMap()
            .ForMember(dest => dest.NameAr, opt => opt.MapFrom(src => src.LookupEn))
            .ForMember(dest => dest.NameEn, opt => opt.MapFrom(src => src.LookupEn));
        CreateMap<LookupType, LookupTypeModel>().ReverseMap();
        CreateMap<BaseLookupModel, core.Entities.Master.Service>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.NameEn))
            .ReverseMap();

        #endregion

        #region Login
        CreateMap<UserProfileModel, UserProfile>().ReverseMap();
        CreateMap<LinkedAcccountUserProfile, UserProfile>().ReverseMap();
        CreateMap<Company, CompanyModel>().ReverseMap();
        CreateMap<Company, ListCompanyModel>().ReverseMap();
        CreateMap<LinkedAccount, LinkedAccountModel>().ReverseMap();
        //CreateMap<UserProfile, UserProfileModel>();
        //CreateMap<UserProfileTestModel, UserProfileModel>();
        CreateMap<PrivilegeModel, Privilege>().ReverseMap();
        CreateMap<RoleModel, ApplicationRole>().ReverseMap();
        CreateMap<ApplicationUser, UserProfileModel>()
            .ForMember(cfg => cfg.Address, cfg => cfg.MapFrom(x => x.Profile.Address))
            .ForMember(cfg => cfg.FullNameEn, cfg => cfg.MapFrom(x => x.Profile.FullNameEn))
            .ForMember(cfg => cfg.UserId, cfg => cfg.MapFrom(x => x.Id))
            .ForMember(cfg => cfg.Id, cfg => cfg.MapFrom(x => 0))
            .ForMember(cfg => cfg.UserName, cfg => cfg.MapFrom(x => x.UserName))
            .ReverseMap()
            .ForPath(cfg => cfg.Profile.Address, cfg => cfg.MapFrom(x => x.Address))
            .ForPath(cfg => cfg.Profile.FullNameEn, cfg => cfg.MapFrom(x => x.FullNameEn));

        #endregion

        #region Setting
        CreateMap<EnumMainModel, EnumMain>();
        CreateMap<EnumMain, EnumMainModel>();
        CreateMap<EnumValueModel, EnumValue>().ReverseMap();
        CreateMap<EnumValue, EnumValue>();
        CreateMap<SubEnumValueModel, SubEnumValue>().ReverseMap();
        CreateMap<BaseLookupModel, EnumValue>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.NameEn))
            .ReverseMap();
        CreateMap<SocialMediaLinks, LinksModel>().ReverseMap();
        CreateMap<MailTemplate, MailTemplateModel>().ReverseMap();
        CreateMap<MailTemplateParameterModel, MailTemplateParameter>().ReverseMap();
        CreateMap<Survey, SurveyModel>().ReverseMap();
        CreateMap<SurveyQuestion, SurveyQuestionModel>().ReverseMap();
        CreateMap<EntityType, EntityTypeModel>().ReverseMap();
        CreateMap<NonObjection, NonObjectionModel>().ReverseMap();
        CreateMap<SystemSettingModel, SystemSetting>()
            .ForMember(dest => dest.Service, opt => opt.Ignore())
            .ReverseMap();
        #endregion

        #region Master
        CreateMap<AboutUsModel, AboutUs>();
        CreateMap<AboutUs, AboutUsModel>();
        //reverse map make like tow line of code
        CreateMap<TermsAndConditionsModel, TermsAndConditions>().ReverseMap();
        CreateMap<PrivacyPolicyModel, PrivacyPolicy>().ReverseMap();
        CreateMap<FaqModel, Faq>().ReverseMap();
        CreateMap<ContactUsModel, ContactUs>().ReverseMap();
        CreateMap<RateModel, Rate>().ReverseMap();
        CreateMap<SubscribeModel, Subscribe>().ReverseMap();
        CreateMap<FeedBackModel, FeedBack>().ReverseMap();
        CreateMap<FeedBackResultModel, FeedBackResult>().ReverseMap();
        CreateMap<FeedBackQuestionCheckedModel, FeedBackQuestionChecked>().ReverseMap();
        CreateMap<ServiceModel, core.Entities.Master.Service>().ReverseMap();
        CreateMap<FeedBackModel, FeedBack>().ReverseMap();
        CreateMap<ServiceEntityTypeModel, ServiceEntityType>().ReverseMap();
        CreateMap<SupportService, SupportServiceModel>().ReverseMap();

        #endregion

        #region Economics
        CreateMap<ClassificationGroupModel, ClassificationGroup>().ReverseMap();
        CreateMap<CategoryModel, Category>().ReverseMap();
        #endregion

        #region Services
        CreateMap<CategoryModel, Category>().ReverseMap();
        CreateMap<ReplyMessageModel, ReplyMessage>().ReverseMap();
        CreateMap<TakeDecisionModel, ReplyMessage>().ReverseMap();
        CreateMap<TakeDecisionModel, ReplyMessage>().ReverseMap();
        CreateMap<UpdateInternalMeetingRequestNameModel, ApplicationInboxRequest>().ReverseMap();
        CreateMap<UpdateInternalMeetingRequestDateModel, ApplicationInboxRequest>().ReverseMap();
        CreateMap<ReportBaseRequestReadModel, ApplicationInboxRequest>().ReverseMap();

        #region Workshop
        CreateMap<MeetingRequestModificationDateModel, Workshop>().ReverseMap();
        CreateMap<MeetingRequestModificationPlaceModel, Workshop>().ReverseMap();
        CreateMap<MeetingHostPlaceReadModel, Workshop>().ReverseMap();
        CreateMap<MeetingRequestModificationDateModel, ApplicationInboxRequest>().ReverseMap();
        CreateMap<SubLookupModel, SubLookup>().ReverseMap();
        CreateMap<SubLookupModel, Workshop>().ReverseMap();
        CreateMap<LookupModel, LookUp>().ReverseMap();
        CreateMap<CreateWorkshopModel, Workshop>().ReverseMap();
        CreateMap<WorkshopRequirementsCompletionModel, Workshop>().ReverseMap();
        CreateMap<WorkshopDetailsReadModel, Workshop>().ReverseMap();
        CreateMap<LookupModel, Workshop>();
        CreateMap<WriteCapabilitiesHeadquarterModel, Workshop>();

        CreateMap<MeetingHostPlaceModel, Workshop>()
            .ForMember(
                x => x.Halls,
                cfg => cfg.MapFrom(x => x.HallIds.Select(hall => new WorkshopHall() { FKHallId = hall.FkHallId }))
            )
            .ReverseMap()
            .ForMember(
                x => x.HallIds,
                cfg =>
                    cfg.MapFrom(x =>
                        x.Halls.Any()
                            ? x.Halls.Select(hall => new MeetingWriteHallModel() { FkHallId = hall.FKHallId }).ToList()
                            : new()
                    )
            );

        CreateMap<MeetingRequestApprovalModel, Workshop>().ReverseMap();
        CreateMap<MeetingRequestCategoryAndAddressModel, Workshop>()
            .ForMember(
                x => x.WorkshopMediaCoverageLevels,
                cfg =>
                    cfg.MapFrom(x =>
                        x.MeetingMediaCoverageLevels.Select(media => new WorkshopMediaCoverageLevel()
                        {
                            FkMediaCoverageLevelId = media.FkMediaCoverageLevel,
                        })
                    )
            )
            .ReverseMap()
            .ForMember(
                x => x.MeetingMediaCoverageLevels,
                cfg =>
                    cfg.MapFrom(x =>
                        x.WorkshopMediaCoverageLevels.Any()
                            ? x
                                .WorkshopMediaCoverageLevels.Select(x => new MeetingMediaCoverageLevelModel()
                                {
                                    FkMediaCoverageLevel = x.FkMediaCoverageLevelId,
                                })
                                .ToList()
                            : new()
                    )
            );
        CreateMap<MeetingRequestDataModel, Workshop>().ReverseMap();
        CreateMap<MeetingRequestOwnerDataModel, Workshop>().ReverseMap();

        CreateMap<WorkshopReadModel, Workshop>()
            .ReverseMap()
            .ForMember(x => x.MeetingRequestDetails, cfg => cfg.MapFrom(src => src));

        CreateMap<MeetingHostPlaceModel, Workshop>().ReverseMap();
        CreateMap<MeetingHostPlaceReadModel, Workshop>().ReverseMap();

        CreateMap<MeetingRequestApprovalReadModel, Workshop>().ReverseMap();
        CreateMap<MeetingRequestCategoryAndAddressReadModel, Workshop>().ReverseMap();
        CreateMap<MeetingRequestDataReadModel, Workshop>().ReverseMap();
        CreateMap<MeetingRequestOwnerDataReadModel, Workshop>().ReverseMap();

        CreateMap<ServiceModel, core.Entities.Master.Service>().ReverseMap();
        CreateMap<ServiceModel, core.Entities.Master.Service>().ReverseMap();
        #endregion

        #region Exhibition

        #region Informative
        CreateMap<InformativeReadModel, Informative>().ReverseMap();

        CreateMap<InformativeMainDataModel, Informative>().ReverseMap();
        CreateMap<InformativeAttendanceModel, Informative>().ReverseMap();
        CreateMap<InformativeDateModel, Informative>().ReverseMap();
        CreateMap<InformativeEventManagerModel, Informative>().ReverseMap();
        CreateMap<InformativePlaceModel, Informative>().ReverseMap();
        CreateMap<TermsAndConditionsAgreementModel, Informative>().ReverseMap();
        CreateMap<ProductServiceTypeModel, ProductServiceType>().ReverseMap();
        CreateMap<InformativeHallModel, InformativeHall>().ReverseMap();
        CreateMap<ExhibitionPaymentMethodsModel, InformativePaymentMethods>().ReverseMap();
        CreateMap<ExhibitionTargetGroupsModel, InformativeTargetGroups>().ReverseMap();
        CreateMap<InformativeRequestFilesModel, InformativeRequestFiles>().ReverseMap();
        CreateMap<InformativeMediaCoverageLevelModel, InformativeMediaCoverageLevel>().ReverseMap();
        CreateMap<InformativeDetailsModel, Informative>().ReverseMap();
        CreateMap<InformativeModel, Informative>();
        //    .ForMember(d => d.Id, opt => opt.Ignore()) // update existing
        //    .ForMember(d => d.ProductServiceType, opt => opt.Ignore())
        //    .ForMember(d => d.Halls, opt => opt.Ignore())
        //    .AfterMap(
        //        (s, d, ctx) =>
        //        {
        //            if (s.InformativeMainData != null)
        //                ctx.Mapper.Map(s.InformativeMainData, d);
        //            if (s.InformativeAttendance != null)
        //                ctx.Mapper.Map(s.InformativeAttendance, d);
        //            if (s.InformativeDate != null)
        //                ctx.Mapper.Map(s.InformativeDate, d);
        //            if (s.InformativeEventManager != null)
        //                ctx.Mapper.Map(s.InformativeEventManager, d);
        //            if (s.InformativePlace != null)
        //                ctx.Mapper.Map(s.InformativePlace, d);
        //        }
        //    )
        //    .ReverseMap();
        CreateMap<MigrateInformativeModel, Informative>().ReverseMap();

        #endregion

        #region Awareness
        CreateMap<AwarenessMainDataModel, Awareness>().ReverseMap();
        CreateMap<AwarenessAttendanceModel, Awareness>().ReverseMap();
        CreateMap<AwarenessDateModel, Awareness>().ReverseMap();
        CreateMap<AwarenessEventManagerModel, Awareness>().ReverseMap();
        CreateMap<AwarenessPlaceModel, Awareness>().ReverseMap();
        CreateMap<AwarenessProductServiceTypeModel, AwarenessProductServiceType>().ReverseMap();
        CreateMap<AwarenessHallModel, AwarenessHall>().ReverseMap();
        CreateMap<ExhibitionPaymentMethodsModel, AwarenessPaymentMethods>().ReverseMap();
        CreateMap<ExhibitionTargetGroupsModel, AwarenessTargetGroups>().ReverseMap();
        #endregion

        #region Commercial

        CreateMap<CommercialReadModel, Commercial>().ReverseMap();
        CreateMap<CommercialClassificationAndTitleModel, Commercial>().ReverseMap();
        CreateMap<CommercialAttendanceModel, Commercial>().ReverseMap();
        CreateMap<CommercialDateModel, Commercial>().ReverseMap();
        CreateMap<CommercialOwnerAndStaffModel, Commercial>().ReverseMap();
        CreateMap<CommercialPlaceModel, Commercial>().ReverseMap();
        CreateMap<CommercialParticipantsDataModel, Commercial>().ReverseMap();
        CreateMap<TermsAndConditionsAgreementModel, Commercial>().ReverseMap();
        CreateMap<CommercialDetailsModel, Commercial>().ReverseMap();
        CreateMap<MigrateCommercialModel, Commercial>().ReverseMap();

        CreateMap<CommercialHallModel, CommercialHall>().ReverseMap();
        CreateMap<ExhibitionTargetGroupsModel, CommercialTargetGroups>().ReverseMap();
        CreateMap<CommercialRequestFilesModel, CommercialRequestFiles>().ReverseMap();
        CreateMap<CommercialSponsorsModel, CommercialSponsors>().ReverseMap();
        CreateMap<CommercialTargetEntitiesModel, CommercialTargetEntities>().ReverseMap();
        CreateMap<CommercialProductModel, CommercialProduct>().ReverseMap();
        CreateMap<CommercialRequestFilesModel, CommercialRequestFiles>().ReverseMap();
        CreateMap<CommercialSideEventModel, CommercialSideEvent>().ReverseMap();
        CreateMap<CommercialInternationalPreviousEventLocationModel, CommercialInternationalPreviousEventLocation>()
            .ReverseMap();

        CreateMap<CommercialLocalPreviousEventLocationModel, CommercialLocalPreviousEventLocation>().ReverseMap();
        CreateMap<CommercialMediaCoverageLevelModel, CommercialMediaCoverageLevel>().ReverseMap();

        #endregion

        #region Consumptive
        CreateMap<ConsumptiveClassificationAndTitleModel, Consumptive>().ReverseMap();
        CreateMap<ConsumptiveAttendanceModel, Consumptive>().ReverseMap();
        CreateMap<ConsumptiveDateModel, Consumptive>().ReverseMap();
        CreateMap<ConsumptiveOwnerAndStaffModel, Consumptive>().ReverseMap();
        CreateMap<ConsumptivePlaceModel, Consumptive>().ReverseMap();
        CreateMap<ConsumptiveParticipantsDataModel, Consumptive>().ReverseMap();
        CreateMap<TermsAndConditionsAgreementModel, Consumptive>().ReverseMap();
        CreateMap<ConsumptiveDetailsModel, Consumptive>().ReverseMap();
        CreateMap<MigrateConsumptiveModel, Consumptive>().ReverseMap();

        CreateMap<ConsumptiveHallModel, ConsumptiveHall>().ReverseMap();
        CreateMap<ExhibitionTargetGroupsModel, ConsumptiveTargetGroups>().ReverseMap();
        CreateMap<ConsumptiveSponsorsModel, ConsumptiveSponsors>().ReverseMap();
        CreateMap<ConsumptiveTargetEntitiesModel, ConsumptiveTargetEntities>().ReverseMap();
        CreateMap<ConsumptiveProductModel, ConsumptiveProduct>().ReverseMap();
        CreateMap<ConsumptiveSideEventModel, ConsumptiveSideEvent>().ReverseMap();
        CreateMap<ConsumptiveLocalPreviousEventLocationModel, ConsumptiveLocalPreviousEventLocation>().ReverseMap();
        CreateMap<ConsumptiveMediaCoverageLevelModel, ConsumptiveMediaCoverageLevel>().ReverseMap();
        CreateMap<ConsumptiveDatesModel, ConsumptiveDates>().ReverseMap();
        CreateMap<ExhibitionPaymentMethodsModel, ConsumptivePaymentMethods>().ReverseMap();
        CreateMap<ConsumptiveAttendanceTypeModel, ConsumptiveAttendanceType>().ReverseMap();

        #endregion

        #endregion

        #region Summit
        #region Forum


        CreateMap<ForumClassificationAndTitleModel, Forum>()
            .ForMember(
                dest => dest.ForumLocalPreviousEventLocation,
                opt => opt.MapFrom(src => src.SummitLocalPreviousEventLocation)
            )
            .ForMember(
                dest => dest.ForumInternationalPreviousEventLocation,
                opt => opt.MapFrom(src => src.SummitInternationalPreviousEventLocation)
            )
            .ForMember(dest => dest.ForumMediaCoverageLevels, opt => opt.MapFrom(src => src.SummitMediaCoverageLevels))
            .ReverseMap()
            .ForMember(
                dest => dest.SummitLocalPreviousEventLocation,
                opt => opt.MapFrom(src => src.ForumLocalPreviousEventLocation)
            )
            .ForMember(
                dest => dest.SummitInternationalPreviousEventLocation,
                opt => opt.MapFrom(src => src.ForumInternationalPreviousEventLocation)
            )
            .ForMember(dest => dest.SummitMediaCoverageLevels, opt => opt.MapFrom(src => src.ForumMediaCoverageLevels));
        CreateMap<SummitAttendanceModel, Forum>()
            .ForMember(dest => dest.ForumTargetGroups, opt => opt.MapFrom(src => src.SummitTargetGroups))
            .ReverseMap()
            .ForMember(dest => dest.SummitTargetGroups, opt => opt.MapFrom(src => src.ForumTargetGroups));

        CreateMap<Forum, ForumDetailsModel>().IncludeBase<Forum, SummitDetailsModel>();

        CreateMap<SummitDateModel, Forum>().ReverseMap();
        CreateMap<SummitSpeakersParticipantsModel, Forum>().ReverseMap();
        CreateMap<SummitOwnerAndStaffModel, Forum>().ReverseMap();
        CreateMap<SummitPlaceModel, Forum>().ReverseMap();
        CreateMap<ForumParticipantsDataModel, Forum>()
            .ForMember(dest => dest.ForumSideEvent, opt => opt.MapFrom(src => src.SummitSideEvent))
            .ForMember(dest => dest.ForumSponsors, opt => opt.MapFrom(src => src.SummitSponsors))
            .ForMember(dest => dest.ForumTargetEntities, opt => opt.MapFrom(src => src.SummitTargetEntities))
            .ReverseMap()
            .ForMember(dest => dest.SummitSideEvent, opt => opt.MapFrom(src => src.ForumSideEvent))
            .ForMember(dest => dest.SummitSponsors, opt => opt.MapFrom(src => src.ForumSponsors))
            .ForMember(dest => dest.SummitTargetEntities, opt => opt.MapFrom(src => src.ForumTargetEntities));
        CreateMap<TermsAndConditionsAgreementModel, Forum>().ReverseMap();
        CreateMap<SummitSpeakersParticipantsModel, Forum>()
            .ForMember(d => d.ForumExternalSpeaker, o => o.MapFrom(s => s.SummitExternalSpeaker))
            .ForMember(d => d.ForumInternalSpeakers, o => o.MapFrom(s => s.SummitInternalSpeaker))
            .ForMember(d => d.ForumParticipatingCountries, o => o.MapFrom(s => s.SummitParticipatingCountries))
            .ReverseMap()
            .ForMember(d => d.SummitExternalSpeaker, o => o.MapFrom(s => s.ForumExternalSpeaker))
            .ForMember(d => d.SummitInternalSpeaker, o => o.MapFrom(s => s.ForumInternalSpeakers))
            .ForMember(d => d.SummitParticipatingCountries, o => o.MapFrom(s => s.ForumParticipatingCountries));

        CreateMap<SummitHallModel, ForumHall>().ReverseMap();
        CreateMap<SummitTargetGroupsModel, ForumTargetGroups>().ReverseMap();
        CreateMap<SummitSponsorsModel, ForumSponsors>().ReverseMap();
        CreateMap<SummitTargetEntitiesModel, ForumTargetEntities>().ReverseMap();
        CreateMap<SummitSideEventModel, ForumSideEvent>().ReverseMap();

        CreateMap<SummitMediaCoverageLevelModel, ForumMediaCoverageLevel>().ReverseMap();
        CreateMap<SummitExternalSpeakerModel, ForumExternalSpeaker>().ReverseMap();
        CreateMap<SummitInternalSpeakerModel, ForumInternalSpeaker>().ReverseMap();
        CreateMap<SummitExternalSpeakerModel, ConferenceExternalSpeaker>().ReverseMap();
        CreateMap<SummitInternalSpeakerModel, ConferenceInternalSpeaker>().ReverseMap();
        CreateMap<SummitExternalSpeakerModel, SeminarExternalSpeaker>().ReverseMap();
        CreateMap<SummitInternalSpeakerModel, SeminarInternalSpeaker>().ReverseMap();

        CreateMap<SummitLocalPreviousEventLocationModel, ForumLocalPreviousEventLocation>().ReverseMap();
        CreateMap<SummitInternationalPreviousEventLocationModel, ForumInternationalPreviousEventLocation>()
            .ReverseMap();
        CreateMap<SummitParticipatingCountriesModel, ForumParticipatingCountries>().ReverseMap();

        CreateMap<SummitDetailsModel, Forum>()
            // Halls
            .ForMember(d => d.Halls, o => o.MapFrom(s => s.Halls))
            // Side events / Sponsors / Target entities
            .ForMember(d => d.ForumSideEvent, o => o.MapFrom(s => s.SummitSideEvent))
            .ForMember(d => d.ForumSponsors, o => o.MapFrom(s => s.SummitSponsors))
            .ForMember(d => d.ForumTargetEntities, o => o.MapFrom(s => s.SummitTargetEntities))
            // Media coverage / previous locations
            .ForMember(d => d.ForumMediaCoverageLevels, o => o.MapFrom(s => s.SummitMediaCoverageLevels))
            .ForMember(d => d.ForumLocalPreviousEventLocation, o => o.MapFrom(s => s.SummitLocalPreviousEventLocation))
            .ForMember(
                d => d.ForumInternationalPreviousEventLocation,
                o => o.MapFrom(s => s.SummitInternationalPreviousEventLocation)
            )
            .ForMember(dest => dest.ForumTargetGroups, opt => opt.MapFrom(src => src.SummitTargetGroups))
            // Speakers + participating countries
            .ForMember(d => d.ForumExternalSpeaker, o => o.MapFrom(s => s.SummitExternalSpeaker))
            .ForMember(d => d.ForumInternalSpeakers, o => o.MapFrom(s => s.SummitInternalSpeaker))
            .ForMember(d => d.ForumParticipatingCountries, o => o.MapFrom(s => s.SummitParticipatingCountries))
            .ForMember(d => d.OtherTargetEntity, o => o.MapFrom(s => s.OtherTargetEntity))
            .ReverseMap()
            .ForMember(d => d.Halls, o => o.MapFrom(s => s.Halls))
            .ForMember(d => d.SummitSideEvent, o => o.MapFrom(s => s.ForumSideEvent))
            .ForMember(d => d.SummitSponsors, o => o.MapFrom(s => s.ForumSponsors))
            .ForMember(d => d.SummitTargetEntities, o => o.MapFrom(s => s.ForumTargetEntities))
            .ForMember(d => d.SummitMediaCoverageLevels, o => o.MapFrom(s => s.ForumMediaCoverageLevels))
            .ForMember(d => d.SummitLocalPreviousEventLocation, o => o.MapFrom(s => s.ForumLocalPreviousEventLocation))
            .ForMember(
                d => d.SummitInternationalPreviousEventLocation,
                o => o.MapFrom(s => s.ForumInternationalPreviousEventLocation)
            )
            .ForMember(dest => dest.SummitTargetGroups, opt => opt.MapFrom(src => src.ForumTargetGroups))
            .ForMember(dest => dest.OtherTargetEntity, opt => opt.MapFrom(src => src.OtherTargetEntity))
            .ForMember(d => d.SummitExternalSpeaker, o => o.MapFrom(s => s.ForumExternalSpeaker))
            .ForMember(d => d.SummitInternalSpeaker, o => o.MapFrom(s => s.ForumInternalSpeakers))
            .ForMember(d => d.SummitParticipatingCountries, o => o.MapFrom(s => s.ForumParticipatingCountries));
        CreateMap<MigrateForumModel, Forum>().ReverseMap();

        #endregion
        #region Forum Modification
        CreateMap<ForumModification, ForumModificationModel>().ReverseMap(); ////
        CreateMap<ForumModification, ForumModificationConcatedModel>().ReverseMap(); ////
        CreateMap<ForumModification, ForumModificationCreateModel>().ReverseMap(); ////
        CreateMap<ForumModification, ForumModificationPlaceModel>().ReverseMap(); ////
        CreateMap<ForumModification, SummitDeclarationModel>().ReverseMap(); ////
        CreateMap<ForumModification, SummitReasonModificationModel>().ReverseMap(); ////
        CreateMap<ForumModificationHall, ForumModificationHallModel>().ReverseMap(); ////
        CreateMap<ApplicationInboxRequest, ForumModificationModel>().ReverseMap(); ////
        CreateMap<ForumModification, SummitModificationModifiyToggelModel>().ReverseMap(); ////
        CreateMap<ForumModification, ApplicationRequestResponseModel>().ReverseMap(); ////
        CreateMap<ForumModification, Forum>().ReverseMap(); ////
        CreateMap<SummitHallModel, ForumModificationHall>().ReverseMap();
        CreateMap<SummitModificationPlaceModel, ForumModification>().ReverseMap();
        CreateMap<SummitDateModel, ForumModification>().ReverseMap();

        #endregion
        #region Conference


        CreateMap<ConferenceClassificationAndTitleModel, Conference>()
            .ForMember(
                dest => dest.ConferenceLocalPreviousEventLocation,
                opt => opt.MapFrom(src => src.SummitLocalPreviousEventLocation)
            )
            .ForMember(
                dest => dest.ConferenceInternationalPreviousEventLocation,
                opt => opt.MapFrom(src => src.SummitInternationalPreviousEventLocation)
            )
            .ForMember(
                dest => dest.ConferenceMediaCoverageLevels,
                opt => opt.MapFrom(src => src.SummitMediaCoverageLevels)
            )
            .ReverseMap()
            .ForMember(
                dest => dest.SummitLocalPreviousEventLocation,
                opt => opt.MapFrom(src => src.ConferenceLocalPreviousEventLocation)
            )
            .ForMember(
                dest => dest.SummitInternationalPreviousEventLocation,
                opt => opt.MapFrom(src => src.ConferenceInternationalPreviousEventLocation)
            )
            .ForMember(
                dest => dest.SummitMediaCoverageLevels,
                opt => opt.MapFrom(src => src.ConferenceMediaCoverageLevels)
            );
        CreateMap<SummitAttendanceModel, Conference>()
            .ForMember(dest => dest.ConferenceTargetGroups, opt => opt.MapFrom(src => src.SummitTargetGroups))
            .ReverseMap()
            .ForMember(dest => dest.SummitTargetGroups, opt => opt.MapFrom(src => src.ConferenceTargetGroups));

        CreateMap<Conference, ConferenceDetailsModel>().IncludeBase<Conference, SummitDetailsModel>();

        CreateMap<SummitDateModel, Conference>().ReverseMap();
        CreateMap<SummitSpeakersParticipantsModel, Conference>().ReverseMap();
        CreateMap<SummitOwnerAndStaffModel, Conference>().ReverseMap();
        CreateMap<SummitPlaceModel, Conference>().ReverseMap();
        CreateMap<ConferenceParticipantsDataModel, Conference>()
            .ForMember(dest => dest.ConferenceSideEvent, opt => opt.MapFrom(src => src.SummitSideEvent))
            .ForMember(dest => dest.ConferenceSponsors, opt => opt.MapFrom(src => src.SummitSponsors))
            .ForMember(dest => dest.ConferenceTargetEntities, opt => opt.MapFrom(src => src.SummitTargetEntities))
            .ReverseMap()
            .ForMember(dest => dest.SummitSideEvent, opt => opt.MapFrom(src => src.ConferenceSideEvent))
            .ForMember(dest => dest.SummitSponsors, opt => opt.MapFrom(src => src.ConferenceSponsors))
            .ForMember(dest => dest.SummitTargetEntities, opt => opt.MapFrom(src => src.ConferenceTargetEntities));
        CreateMap<TermsAndConditionsAgreementModel, Conference>().ReverseMap();
        CreateMap<SummitSpeakersParticipantsModel, Conference>()
            .ForMember(d => d.ConferenceExternalSpeaker, o => o.MapFrom(s => s.SummitExternalSpeaker))
            .ForMember(d => d.ConferenceInternalSpeakers, o => o.MapFrom(s => s.SummitInternalSpeaker))
            .ForMember(d => d.ConferenceParticipatingCountries, o => o.MapFrom(s => s.SummitParticipatingCountries))
            .ReverseMap()
            .ForMember(d => d.SummitExternalSpeaker, o => o.MapFrom(s => s.ConferenceExternalSpeaker))
            .ForMember(d => d.SummitInternalSpeaker, o => o.MapFrom(s => s.ConferenceInternalSpeakers))
            .ForMember(d => d.SummitParticipatingCountries, o => o.MapFrom(s => s.ConferenceParticipatingCountries));

        CreateMap<SummitHallModel, ConferenceHall>().ReverseMap();
        CreateMap<SummitTargetGroupsModel, ConferenceTargetGroups>().IgnoreLookupNavigations().ReverseMap();
        CreateMap<SummitSponsorsModel, ConferenceSponsors>().ReverseMap();
        CreateMap<SummitTargetEntitiesModel, ConferenceTargetEntities>().IgnoreLookupNavigations().ReverseMap();
        CreateMap<SummitSideEventModel, ConferenceSideEvent>().ReverseMap();
        CreateMap<SummitLocalPreviousEventLocationModel, SummitLocalPreviousEventLocation>()
            .IgnoreLookupNavigations()
            .ReverseMap();
        CreateMap<SummitMediaCoverageLevelModel, ConferenceMediaCoverageLevel>().IgnoreLookupNavigations().ReverseMap();
        CreateMap<SummitExternalSpeakerModel, ConferenceExternalSpeaker>().ReverseMap();
        CreateMap<SummitInternalSpeakerModel, ConferenceInternalSpeaker>().ReverseMap();

        CreateMap<SummitLocalPreviousEventLocationModel, ConferenceLocalPreviousEventLocation>()
            .IgnoreLookupNavigations()
            .ReverseMap();
        CreateMap<SummitInternationalPreviousEventLocationModel, ConferenceInternationalPreviousEventLocation>()
            .IgnoreLookupNavigations()
            .ReverseMap();
        CreateMap<SummitParticipatingCountriesModel, ConferenceParticipatingCountries>()
            .IgnoreLookupNavigations()
            .ReverseMap();

        CreateMap<SummitDetailsModel, Conference>()
            // Halls
            .ForMember(d => d.Halls, o => o.MapFrom(s => s.Halls))
            // Side events / Sponsors / Target entities
            .ForMember(d => d.ConferenceSideEvent, o => o.MapFrom(s => s.SummitSideEvent))
            .ForMember(d => d.ConferenceSponsors, o => o.MapFrom(s => s.SummitSponsors))
            .ForMember(d => d.ConferenceTargetEntities, o => o.MapFrom(s => s.SummitTargetEntities))
            // Media coverage / previous locations
            .ForMember(d => d.ConferenceMediaCoverageLevels, o => o.MapFrom(s => s.SummitMediaCoverageLevels))
            .ForMember(
                d => d.ConferenceLocalPreviousEventLocation,
                o => o.MapFrom(s => s.SummitLocalPreviousEventLocation)
            )
            .ForMember(
                d => d.ConferenceInternationalPreviousEventLocation,
                o => o.MapFrom(s => s.SummitInternationalPreviousEventLocation)
            )
            .ForMember(dest => dest.ConferenceTargetGroups, opt => opt.MapFrom(src => src.SummitTargetGroups))
            // Speakers + participating countries
            .ForMember(d => d.ConferenceExternalSpeaker, o => o.MapFrom(s => s.SummitExternalSpeaker))
            .ForMember(d => d.ConferenceInternalSpeakers, o => o.MapFrom(s => s.SummitInternalSpeaker))
            .ForMember(d => d.ConferenceParticipatingCountries, o => o.MapFrom(s => s.SummitParticipatingCountries))
            .ForMember(d => d.OtherTargetEntity, o => o.MapFrom(s => s.OtherTargetEntity))
            .ReverseMap()
            .ForMember(d => d.Halls, o => o.MapFrom(s => s.Halls))
            .ForMember(d => d.SummitSideEvent, o => o.MapFrom(s => s.ConferenceSideEvent))
            .ForMember(d => d.SummitSponsors, o => o.MapFrom(s => s.ConferenceSponsors))
            .ForMember(d => d.SummitTargetEntities, o => o.MapFrom(s => s.ConferenceTargetEntities))
            .ForMember(d => d.SummitMediaCoverageLevels, o => o.MapFrom(s => s.ConferenceMediaCoverageLevels))
            .ForMember(
                d => d.SummitLocalPreviousEventLocation,
                o => o.MapFrom(s => s.ConferenceLocalPreviousEventLocation)
            )
            .ForMember(
                d => d.SummitInternationalPreviousEventLocation,
                o => o.MapFrom(s => s.ConferenceInternationalPreviousEventLocation)
            )
            .ForMember(dest => dest.SummitTargetGroups, opt => opt.MapFrom(src => src.ConferenceTargetGroups))
            .ForMember(dest => dest.OtherTargetEntity, opt => opt.MapFrom(src => src.OtherTargetEntity))
            .ForMember(d => d.SummitExternalSpeaker, o => o.MapFrom(s => s.ConferenceExternalSpeaker))
            .ForMember(d => d.SummitInternalSpeaker, o => o.MapFrom(s => s.ConferenceInternalSpeakers))
            .ForMember(d => d.SummitParticipatingCountries, o => o.MapFrom(s => s.ConferenceParticipatingCountries));
        CreateMap<MigrateConferenceModel, Conference>().ReverseMap();

        #endregion
        #region Conference Modification
        CreateMap<ConferenceModification, ConferenceModificationModel>().ReverseMap(); ////
        CreateMap<ConferenceModification, ConferenceModificationConcatedModel>().ReverseMap(); ////
        CreateMap<ConferenceModification, ConferenceModificationCreateModel>().ReverseMap(); ////
        CreateMap<ConferenceModification, ConferenceModificationPlaceModel>().ReverseMap(); ////
        CreateMap<ConferenceModification, SummitDeclarationModel>().ReverseMap(); ////
        CreateMap<ConferenceModification, SummitReasonModificationModel>().ReverseMap(); ////
        CreateMap<ConferenceModificationHall, ConferenceModificationHallModel>().ReverseMap(); ////
        CreateMap<ApplicationInboxRequest, ConferenceModificationModel>().ReverseMap(); ////
        CreateMap<ConferenceModification, SummitModificationModifiyToggelModel>().ReverseMap(); ////
        CreateMap<ConferenceModification, ApplicationRequestResponseModel>().ReverseMap(); ////
        CreateMap<ConferenceModification, Conference>().ReverseMap(); ////
        CreateMap<SummitHallModel, ConferenceModificationHall>().ReverseMap();
        CreateMap<SummitModificationPlaceModel, ConferenceModification>().ReverseMap();
        CreateMap<SummitDateModel, ConferenceModification>().ReverseMap();

        #endregion
        #region Seminar
        CreateMap<SeminarClassificationAndTitleModel, Seminar>().ReverseMap();

        CreateMap<SummitClassificationAndTitleModel, Seminar>()
            .ForMember(
                dest => dest.SeminarInternationalPreviousEventLocation,
                opt => opt.MapFrom(src => src.SummitInternationalPreviousEventLocation)
            )
            .ForMember(
                dest => dest.SeminarLocalPreviousEventLocation,
                opt => opt.MapFrom(src => src.SummitLocalPreviousEventLocation)
            )
            .ForMember(
                dest => dest.SeminarMediaCoverageLevels,
                opt => opt.MapFrom(src => src.SummitMediaCoverageLevels)
            )
            .ReverseMap()
            .ForMember(
                dest => dest.SummitInternationalPreviousEventLocation,
                opt => opt.MapFrom(src => src.SeminarInternationalPreviousEventLocation)
            )
            .ForMember(
                dest => dest.SummitLocalPreviousEventLocation,
                opt => opt.MapFrom(src => src.SeminarLocalPreviousEventLocation)
            )
            .ForMember(
                dest => dest.SummitMediaCoverageLevels,
                opt => opt.MapFrom(src => src.SeminarMediaCoverageLevels)
            );

        CreateMap<SummitAttendanceModel, Seminar>()
            .ForMember(dest => dest.SeminarTargetGroups, opt => opt.MapFrom(src => src.SummitTargetGroups))
            .ReverseMap()
            .ForMember(dest => dest.SummitTargetGroups, opt => opt.MapFrom(src => src.SeminarTargetGroups));

        CreateMap<SummitDateModel, Seminar>().ReverseMap();
        CreateMap<SummitOwnerAndStaffModel, Seminar>().ReverseMap();
        CreateMap<SummitPlaceModel, Seminar>().ReverseMap();

        CreateMap<SeminarParticipantsDataModel, Seminar>()
            .ForMember(dest => dest.SeminarSponsors, opt => opt.MapFrom(src => src.SummitSponsors))
            .ForMember(dest => dest.SeminarTargetEntities, opt => opt.MapFrom(src => src.SummitTargetEntities))
            .ReverseMap()
            .ForMember(dest => dest.SummitSponsors, opt => opt.MapFrom(src => src.SeminarSponsors))
            .ForMember(dest => dest.SummitTargetEntities, opt => opt.MapFrom(src => src.SeminarTargetEntities));

        CreateMap<TermsAndConditionsAgreementModel, Seminar>().ReverseMap();
        CreateMap<SummitSpeakersParticipantsModel, Seminar>()
            .ForMember(d => d.SeminarExternalSpeakers, o => o.MapFrom(s => s.SummitExternalSpeaker))
            .ForMember(d => d.SeminarInternalSpeakers, o => o.MapFrom(s => s.SummitInternalSpeaker))
            .ForMember(d => d.SeminarParticipatingCountries, o => o.MapFrom(s => s.SummitParticipatingCountries))
            .ReverseMap()
            .ForMember(d => d.SummitExternalSpeaker, o => o.MapFrom(s => s.SeminarExternalSpeakers))
            .ForMember(d => d.SummitInternalSpeaker, o => o.MapFrom(s => s.SeminarInternalSpeakers))
            .ForMember(d => d.SummitParticipatingCountries, o => o.MapFrom(s => s.SeminarParticipatingCountries));

        CreateMap<SummitHallModel, SeminarHall>().ReverseMap();
        CreateMap<SummitTargetGroupsModel, SeminarTargetGroups>().ReverseMap();
        CreateMap<SummitSponsorsModel, SeminarSponsors>().ReverseMap();
        CreateMap<SummitTargetEntitiesModel, SeminarTargetEntities>().ReverseMap();
        CreateMap<SummitSideEventModel, SeminarSideEvent>().ReverseMap();
        CreateMap<SummitLocalPreviousEventLocationModel, SeminarLocalPreviousEventLocation>().ReverseMap();
        CreateMap<SummitMediaCoverageLevelModel, SeminarMediaCoverageLevel>().ReverseMap();
        CreateMap<SummitExternalSpeakerModel, SeminarExternalSpeaker>().ReverseMap();
        CreateMap<SummitInternalSpeakerModel, SeminarInternalSpeaker>().ReverseMap();

        CreateMap<SummitParticipatingCountriesModel, SeminarParticipatingCountries>().ReverseMap();
        CreateMap<SummitInternationalPreviousEventLocationModel, SeminarInternationalPreviousEventLocation>()
            .ReverseMap();
        CreateMap<SummitDetailsModel, Seminar>()
            // Halls
            .ForMember(d => d.Halls, o => o.MapFrom(s => s.Halls))
            // Side events / Sponsors / Target entities
            .ForMember(d => d.SeminarSideEvent, o => o.MapFrom(s => s.SummitSideEvent))
            .ForMember(d => d.SeminarSponsors, o => o.MapFrom(s => s.SummitSponsors))
            .ForMember(d => d.SeminarTargetEntities, o => o.MapFrom(s => s.SummitTargetEntities))
            // Media coverage / previous locations
            .ForMember(d => d.SeminarMediaCoverageLevels, o => o.MapFrom(s => s.SummitMediaCoverageLevels))
            .ForMember(d => d.SeminarMediaCoverageLevels, o => o.MapFrom(s => s.SummitMediaCoverageLevels))
            .ForMember(
                d => d.SeminarLocalPreviousEventLocation,
                o => o.MapFrom(s => s.SummitLocalPreviousEventLocation)
            )
            .ForMember(
                d => d.SeminarInternationalPreviousEventLocation,
                o => o.MapFrom(s => s.SummitInternationalPreviousEventLocation)
            )
            .ForMember(dest => dest.SeminarTargetGroups, opt => opt.MapFrom(src => src.SummitTargetGroups))
            // Speakers + participating countries
            .ForMember(d => d.SeminarExternalSpeakers, o => o.MapFrom(s => s.SummitExternalSpeaker))
            .ForMember(d => d.SeminarInternalSpeakers, o => o.MapFrom(s => s.SummitInternalSpeaker))
            .ForMember(d => d.SeminarParticipatingCountries, o => o.MapFrom(s => s.SummitParticipatingCountries))
            .ForMember(d => d.OtherTargetEntity, o => o.MapFrom(s => s.OtherTargetEntity))
            .ReverseMap()
            // ---- Reverse direction explicitly ----
            .ForMember(d => d.Halls, o => o.MapFrom(s => s.Halls))
            .ForMember(d => d.SummitSideEvent, o => o.MapFrom(s => s.SeminarSideEvent))
            .ForMember(d => d.SummitSponsors, o => o.MapFrom(s => s.SeminarSponsors))
            .ForMember(d => d.SummitTargetEntities, o => o.MapFrom(s => s.SeminarTargetEntities))
            .ForMember(d => d.SummitMediaCoverageLevels, o => o.MapFrom(s => s.SeminarMediaCoverageLevels))
            .ForMember(d => d.SummitMediaCoverageLevels, o => o.MapFrom(s => s.SeminarMediaCoverageLevels))
            .ForMember(
                d => d.SummitLocalPreviousEventLocation,
                o => o.MapFrom(s => s.SeminarLocalPreviousEventLocation)
            )
            .ForMember(
                d => d.SummitInternationalPreviousEventLocation,
                o => o.MapFrom(s => s.SeminarInternationalPreviousEventLocation)
            )
            .ForMember(dest => dest.SummitTargetGroups, opt => opt.MapFrom(src => src.SeminarTargetGroups))
            .ForMember(dest => dest.OtherTargetEntity, opt => opt.MapFrom(src => src.OtherTargetEntity))
            .ForMember(d => d.SummitExternalSpeaker, o => o.MapFrom(s => s.SeminarExternalSpeakers))
            .ForMember(d => d.SummitInternalSpeaker, o => o.MapFrom(s => s.SeminarInternalSpeakers))
            .ForMember(d => d.SummitParticipatingCountries, o => o.MapFrom(s => s.SeminarParticipatingCountries));
        CreateMap<MigrateSeminarModel, Seminar>().ReverseMap();

        #endregion
        #region Seminar Modification

        CreateMap<SeminarModification, SeminarModificationModel>().ReverseMap(); ////
        CreateMap<SeminarModification, SeminarModificationConcatedModel>().ReverseMap(); ////
        CreateMap<SeminarModification, SeminarModificationCreateModel>().ReverseMap(); ////
        CreateMap<SeminarModification, SeminarModificationPlaceModel>().ReverseMap(); ////
        CreateMap<SeminarModification, SummitDeclarationModel>().ReverseMap(); ////
        CreateMap<SeminarModification, SummitReasonModificationModel>().ReverseMap(); ////
        CreateMap<SeminarModificationHall, SeminarModificationHallModel>().ReverseMap(); ////
        CreateMap<ApplicationInboxRequest, SeminarModificationModel>().ReverseMap(); ////
        CreateMap<SeminarModification, SummitModificationModifiyToggelModel>().ReverseMap(); ////
        CreateMap<SeminarModification, ApplicationRequestResponseModel>().ReverseMap(); ////
        CreateMap<SeminarModification, Seminar>().ReverseMap(); ////
        CreateMap<SummitModificationPlaceModel, SeminarModification>().ReverseMap(); ////
        CreateMap<SummitHallModel, SeminarModificationHall>().ReverseMap();
        CreateMap<SummitDateModel, SeminarModification>().ReverseMap();
        CreateMap<SummitDetailsModel, SeminarDetailsModel>().ReverseMap();

        #endregion
        #region AccompanyingConsumptive

        CreateMap<MigrateAccompanyingConsumptiveModel, AccompanyingConsumptive>().ReverseMap();
        CreateMap<SummitClassificationAndTitleModel, AccompanyingConsumptive>().ReverseMap();
        CreateMap<SummitClassificationAndTitleModel, AccompanyingConsumptive>()
            .ForMember(
                dest => dest.AccompanyingConsumptiveLocalPreviousEventLocation,
                opt => opt.MapFrom(src => src.SummitLocalPreviousEventLocation)
            )
            .ForMember(
                dest => dest.AccompanyingConsumptiveMediaCoverageLevels,
                opt => opt.MapFrom(src => src.SummitMediaCoverageLevels)
            )
            .ReverseMap()
            .ForMember(
                dest => dest.SummitLocalPreviousEventLocation,
                opt => opt.MapFrom(src => src.AccompanyingConsumptiveLocalPreviousEventLocation)
            )
            .ForMember(
                dest => dest.SummitMediaCoverageLevels,
                opt => opt.MapFrom(src => src.AccompanyingConsumptiveMediaCoverageLevels)
            );
        CreateMap<SummitAttendanceModel, AccompanyingConsumptive>()
            .ForMember(
                dest => dest.AccompanyingConsumptiveTargetGroups,
                opt => opt.MapFrom(src => src.SummitTargetGroups)
            )
            .ReverseMap()
            .ForMember(
                dest => dest.SummitTargetGroups,
                opt => opt.MapFrom(src => src.AccompanyingConsumptiveTargetGroups)
            );

        CreateMap<SummitDateModel, AccompanyingConsumptive>().ReverseMap();
        CreateMap<SummitOwnerAndStaffModel, AccompanyingConsumptive>().ReverseMap();
        CreateMap<SummitPlaceModel, AccompanyingConsumptive>().ReverseMap();

        CreateMap<SummitClassificationAndTitleModel, AccompanyingConsumptive>()
            .ForMember(
                dest => dest.AccompanyingConsumptiveLocalPreviousEventLocation,
                opt => opt.MapFrom(src => src.SummitLocalPreviousEventLocation)
            )
            .ForMember(
                dest => dest.AccompanyingConsumptiveMediaCoverageLevels,
                opt => opt.MapFrom(src => src.SummitMediaCoverageLevels)
            )
            .ReverseMap()
            .ForMember(
                dest => dest.SummitLocalPreviousEventLocation,
                opt => opt.MapFrom(src => src.AccompanyingConsumptiveLocalPreviousEventLocation)
            )
            .ForMember(
                dest => dest.SummitMediaCoverageLevels,
                opt => opt.MapFrom(src => src.AccompanyingConsumptiveMediaCoverageLevels)
            );

        CreateMap<AccompanyingConsumptiveParticipantsDataModel, AccompanyingConsumptive>()
            .ForMember(dest => dest.AccompanyingConsumptiveSideEvent, opt => opt.MapFrom(src => src.SummitSideEvent))
            .ForMember(dest => dest.AccompanyingConsumptiveSponsors, opt => opt.MapFrom(src => src.SummitSponsors))
            .ForMember(dest => dest.AccompanyingConsumptiveSideEvent, opt => opt.MapFrom(src => src.SummitSideEvent))
            .ForMember(dest => dest.AccompanyingConsumptiveSponsors, opt => opt.MapFrom(src => src.SummitSponsors))
            .ForMember(
                dest => dest.AccompanyingConsumptiveTargetEntities,
                opt => opt.MapFrom(src => src.SummitTargetEntities)
            )
            .ReverseMap()
            .ForMember(dest => dest.SummitSideEvent, opt => opt.MapFrom(src => src.AccompanyingConsumptiveSideEvent))
            .ForMember(dest => dest.SummitSponsors, opt => opt.MapFrom(src => src.AccompanyingConsumptiveSponsors))
            .ForMember(dest => dest.SummitSideEvent, opt => opt.MapFrom(src => src.AccompanyingConsumptiveSideEvent))
            .ForMember(dest => dest.SummitSponsors, opt => opt.MapFrom(src => src.AccompanyingConsumptiveSponsors))
            .ForMember(
                dest => dest.SummitTargetEntities,
                opt => opt.MapFrom(src => src.AccompanyingConsumptiveTargetEntities)
            );
        CreateMap<TermsAndConditionsAgreementModel, AccompanyingConsumptive>().ReverseMap();
        CreateMap<SummitSpeakersParticipantsModel, AccompanyingConsumptive>()
            .ForMember(d => d.AccompanyingConsumptiveExternalSpeakers, o => o.MapFrom(s => s.SummitExternalSpeaker))
            .ForMember(d => d.AccompanyingConsumptiveInternalSpeakers, o => o.MapFrom(s => s.SummitInternalSpeaker))
            .ForMember(d => d.AccompanyingConsumptiveExternalSpeakers, o => o.MapFrom(s => s.SummitExternalSpeaker))
            .ForMember(d => d.AccompanyingConsumptiveInternalSpeakers, o => o.MapFrom(s => s.SummitInternalSpeaker))
            .ForMember(
                d => d.AccompanyingConsumptiveParticipatingCountries,
                o => o.MapFrom(s => s.SummitParticipatingCountries)
            )
            .ReverseMap()
            .ForMember(d => d.SummitExternalSpeaker, o => o.MapFrom(s => s.AccompanyingConsumptiveExternalSpeakers))
            .ForMember(d => d.SummitInternalSpeaker, o => o.MapFrom(s => s.AccompanyingConsumptiveInternalSpeakers))
            .ForMember(d => d.SummitExternalSpeaker, o => o.MapFrom(s => s.AccompanyingConsumptiveExternalSpeakers))
            .ForMember(d => d.SummitInternalSpeaker, o => o.MapFrom(s => s.AccompanyingConsumptiveInternalSpeakers))
            .ForMember(
                d => d.SummitParticipatingCountries,
                o => o.MapFrom(s => s.AccompanyingConsumptiveParticipatingCountries)
            );

        CreateMap<SummitHallModel, AccompanyingConsumptiveHall>().ReverseMap();
        CreateMap<SummitTargetGroupsModel, AccompanyingConsumptiveTargetGroup>().ReverseMap();
        CreateMap<SummitSponsorsModel, AccompanyingConsumptiveSponsors>().ReverseMap();
        CreateMap<SummitTargetEntitiesModel, AccompanyingConsumptiveTargetEntities>().ReverseMap();
        CreateMap<SummitSideEventModel, AccompanyingConsumptiveSideEvent>().ReverseMap();
        CreateMap<SummitLocalPreviousEventLocationModel, SummitLocalPreviousEventLocation>().ReverseMap();
        CreateMap<SummitMediaCoverageLevelModel, AccompanyingConsumptiveMediaCoverageLevel>().ReverseMap();
        CreateMap<SummitExternalSpeakerModel, AccompanyingConsumptiveExternalSpeaker>().ReverseMap();
        CreateMap<SummitInternalSpeakerModel, AccompanyingConsumptiveInternalSpeaker>().ReverseMap();
        CreateMap<AccompanyingConsumptiveProductModel, AccompanyingConsumptiveProduct>().ReverseMap();

        CreateMap<SummitParticipatingCountriesModel, AccompanyingConsumptiveParticipatingCountries>().ReverseMap();

        CreateMap<SummitLocalPreviousEventLocationModel, AccompanyingConsumptiveLocalPreviousEventLocation>()
            .ReverseMap();
        CreateMap<SummitDetailsModel, AccompanyingConsumptive>()
            // Halls
            .ForMember(d => d.Halls, o => o.MapFrom(s => s.Halls))
            // Side events / Sponsors / Target entities
            .ForMember(d => d.AccompanyingConsumptiveSideEvent, o => o.MapFrom(s => s.SummitSideEvent))
            .ForMember(d => d.AccompanyingConsumptiveSponsors, o => o.MapFrom(s => s.SummitSponsors))
            .ForMember(d => d.AccompanyingConsumptiveTargetEntities, o => o.MapFrom(s => s.SummitTargetEntities))
            .ForMember(d => d.AccompanyingConsumptiveTargetGroups, o => o.MapFrom(s => s.SummitTargetGroups))
            // Media coverage / previous locations
            .ForMember(
                d => d.AccompanyingConsumptiveMediaCoverageLevels,
                o => o.MapFrom(s => s.SummitMediaCoverageLevels)
            )
            .ForMember(
                d => d.AccompanyingConsumptiveLocalPreviousEventLocation,
                o => o.MapFrom(s => s.SummitLocalPreviousEventLocation)
            )
            // Speakers + participating countries
            .ForMember(d => d.AccompanyingConsumptiveExternalSpeakers, o => o.MapFrom(s => s.SummitExternalSpeaker))
            .ForMember(d => d.AccompanyingConsumptiveInternalSpeakers, o => o.MapFrom(s => s.SummitInternalSpeaker))
            .ForMember(d => d.AccompanyingConsumptiveExternalSpeakers, o => o.MapFrom(s => s.SummitExternalSpeaker))
            .ForMember(d => d.AccompanyingConsumptiveInternalSpeakers, o => o.MapFrom(s => s.SummitInternalSpeaker))
            .ForMember(
                d => d.AccompanyingConsumptiveParticipatingCountries,
                o => o.MapFrom(s => s.SummitParticipatingCountries)
            )
            .ReverseMap()
            .ForMember(d => d.Halls, o => o.MapFrom(s => s.Halls))
            .ForMember(d => d.SummitSideEvent, o => o.MapFrom(s => s.AccompanyingConsumptiveSideEvent))
            .ForMember(d => d.SummitSponsors, o => o.MapFrom(s => s.AccompanyingConsumptiveSponsors))
            .ForMember(d => d.SummitTargetEntities, o => o.MapFrom(s => s.AccompanyingConsumptiveTargetEntities))
            .ForMember(d => d.SummitTargetGroups, o => o.MapFrom(s => s.AccompanyingConsumptiveTargetGroups))
            .ForMember(d => d.SummitSideEvent, o => o.MapFrom(s => s.AccompanyingConsumptiveSideEvent))
            .ForMember(d => d.SummitSponsors, o => o.MapFrom(s => s.AccompanyingConsumptiveSponsors))
            .ForMember(d => d.SummitTargetEntities, o => o.MapFrom(s => s.AccompanyingConsumptiveTargetEntities))
            .ForMember(d => d.SummitTargetGroups, o => o.MapFrom(s => s.AccompanyingConsumptiveTargetGroups))
            .ForMember(
                d => d.SummitMediaCoverageLevels,
                o => o.MapFrom(s => s.AccompanyingConsumptiveMediaCoverageLevels)
            )
            .ForMember(
                d => d.SummitLocalPreviousEventLocation,
                o => o.MapFrom(s => s.AccompanyingConsumptiveLocalPreviousEventLocation)
            )
            .ForMember(d => d.SummitExternalSpeaker, o => o.MapFrom(s => s.AccompanyingConsumptiveExternalSpeakers))
            .ForMember(d => d.SummitInternalSpeaker, o => o.MapFrom(s => s.AccompanyingConsumptiveInternalSpeakers))
            .ForMember(d => d.SummitExternalSpeaker, o => o.MapFrom(s => s.AccompanyingConsumptiveExternalSpeakers))
            .ForMember(d => d.SummitInternalSpeaker, o => o.MapFrom(s => s.AccompanyingConsumptiveInternalSpeakers))
            .ForMember(
                d => d.SummitParticipatingCountries,
                o => o.MapFrom(s => s.AccompanyingConsumptiveParticipatingCountries)
            );

        #endregion
        #region AccompanyingConsumptive Modification
        CreateMap<AccompanyingConsumptiveModification, AccompanyingConsumptiveModificationModel>().ReverseMap(); ////
        CreateMap<AccompanyingConsumptiveModification, AccompanyingConsumptiveModificationConcatedModel>().ReverseMap(); ////
        CreateMap<AccompanyingConsumptiveModification, AccompanyingConsumptiveModificationCreateModel>().ReverseMap(); ////
        CreateMap<AccompanyingConsumptiveModification, AccompanyingConsumptiveModificationPlaceModel>().ReverseMap(); ////
        CreateMap<AccompanyingConsumptiveModification, SummitDeclarationModel>().ReverseMap(); ////
        CreateMap<AccompanyingConsumptiveModification, SummitReasonModificationModel>().ReverseMap(); ////
        CreateMap<AccompanyingConsumptiveModificationHall, AccompanyingConsumptiveModificationHallModel>().ReverseMap(); ////
        CreateMap<ApplicationInboxRequest, AccompanyingConsumptiveModificationModel>().ReverseMap(); ////
        CreateMap<AccompanyingConsumptiveModification, SummitModificationModifiyToggelModel>().ReverseMap(); ////
        CreateMap<AccompanyingConsumptiveModification, ApplicationRequestResponseModel>().ReverseMap(); ////
        CreateMap<AccompanyingConsumptiveModification, AccompanyingConsumptive>().ReverseMap(); ////
        CreateMap<SummitModificationPlaceModel, AccompanyingConsumptiveModification>().ReverseMap(); ////
        CreateMap<SummitHallModel, AccompanyingConsumptiveModificationHall>().ReverseMap();
        CreateMap<SummitDateModel, AccompanyingConsumptiveModification>().ReverseMap();
        CreateMap<SummitDetailsModel, AccompanyingConsumptiveDetailsModel>().ReverseMap();

        #endregion
        #region AccompanyingCommercial
        CreateMap<MigrateAccompanyingCommercialModel, AccompanyingCommercial>().ReverseMap();

        CreateMap<AccompanyingCommercialClassificationAndTitleModel, AccompanyingCommercial>().ReverseMap();
        CreateMap<AccompanyingCommercialClassificationAndTitleModel, AccompanyingCommercial>().ReverseMap();

        CreateMap<SummitClassificationAndTitleModel, AccompanyingCommercial>()
            .ForMember(
                dest => dest.AccompanyingCommercialInternationalPreviousEventLocation,
                opt => opt.MapFrom(src => src.SummitInternationalPreviousEventLocation)
            )
            .ForMember(
                dest => dest.AccompanyingCommercialLocalPreviousEventLocation,
                opt => opt.MapFrom(src => src.SummitLocalPreviousEventLocation)
            )
            .ForMember(
                dest => dest.AccompanyingCommercialMediaCoverageLevels,
                opt => opt.MapFrom(src => src.SummitMediaCoverageLevels)
            )
            .ReverseMap()
            .ForMember(
                dest => dest.SummitInternationalPreviousEventLocation,
                opt => opt.MapFrom(src => src.AccompanyingCommercialInternationalPreviousEventLocation)
            )
            .ForMember(
                dest => dest.SummitLocalPreviousEventLocation,
                opt => opt.MapFrom(src => src.AccompanyingCommercialLocalPreviousEventLocation)
            )
            .ForMember(
                dest => dest.SummitMediaCoverageLevels,
                opt => opt.MapFrom(src => src.AccompanyingCommercialMediaCoverageLevels)
            );

        CreateMap<SummitAttendanceModel, AccompanyingCommercial>()
            .ForMember(
                dest => dest.AccompanyingCommercialTargetGroups,
                opt => opt.MapFrom(src => src.SummitTargetGroups)
            )
            .ReverseMap()
            .ForMember(
                dest => dest.SummitTargetGroups,
                opt => opt.MapFrom(src => src.AccompanyingCommercialTargetGroups)
            );

        CreateMap<SummitDateModel, AccompanyingCommercial>().ReverseMap();
        CreateMap<SummitOwnerAndStaffModel, AccompanyingCommercial>().ReverseMap();
        CreateMap<SummitPlaceModel, AccompanyingCommercial>().ReverseMap();

        CreateMap<AccompanyingCommercialParticipantsDataModel, AccompanyingCommercial>()
            .ForMember(dest => dest.AccompanyingCommercialSideEvent, opt => opt.MapFrom(src => src.SummitSideEvent))
            .ForMember(dest => dest.AccompanyingCommercialSponsors, opt => opt.MapFrom(src => src.SummitSponsors))
            .ForMember(dest => dest.AccompanyingCommercialSideEvent, opt => opt.MapFrom(src => src.SummitSideEvent))
            .ForMember(dest => dest.AccompanyingCommercialSponsors, opt => opt.MapFrom(src => src.SummitSponsors))
            .ForMember(
                dest => dest.AccompanyingCommercialTargetEntities,
                opt => opt.MapFrom(src => src.SummitTargetEntities)
            )
            .ReverseMap()
            .ForMember(dest => dest.SummitSideEvent, opt => opt.MapFrom(src => src.AccompanyingCommercialSideEvent))
            .ForMember(dest => dest.SummitSponsors, opt => opt.MapFrom(src => src.AccompanyingCommercialSponsors))
            .ForMember(dest => dest.SummitSideEvent, opt => opt.MapFrom(src => src.AccompanyingCommercialSideEvent))
            .ForMember(dest => dest.SummitSponsors, opt => opt.MapFrom(src => src.AccompanyingCommercialSponsors))
            .ForMember(
                dest => dest.SummitTargetEntities,
                opt => opt.MapFrom(src => src.AccompanyingCommercialTargetEntities)
            );

        CreateMap<TermsAndConditionsAgreementModel, AccompanyingCommercial>().ReverseMap();
        CreateMap<SummitSpeakersParticipantsModel, AccompanyingCommercial>()
            .ForMember(d => d.AccompanyingCommercialExternalSpeakers, o => o.MapFrom(s => s.SummitExternalSpeaker))
            .ForMember(d => d.AccompanyingCommercialInternalSpeakers, o => o.MapFrom(s => s.SummitInternalSpeaker))
            .ForMember(d => d.AccompanyingCommercialExternalSpeakers, o => o.MapFrom(s => s.SummitExternalSpeaker))
            .ForMember(d => d.AccompanyingCommercialInternalSpeakers, o => o.MapFrom(s => s.SummitInternalSpeaker))
            .ForMember(
                d => d.AccompanyingCommercialParticipatingCountries,
                o => o.MapFrom(s => s.SummitParticipatingCountries)
            )
            .ReverseMap()
            .ForMember(d => d.SummitExternalSpeaker, o => o.MapFrom(s => s.AccompanyingCommercialExternalSpeakers))
            .ForMember(d => d.SummitInternalSpeaker, o => o.MapFrom(s => s.AccompanyingCommercialInternalSpeakers))
            .ForMember(d => d.SummitExternalSpeaker, o => o.MapFrom(s => s.AccompanyingCommercialExternalSpeakers))
            .ForMember(d => d.SummitInternalSpeaker, o => o.MapFrom(s => s.AccompanyingCommercialInternalSpeakers))
            .ForMember(
                d => d.SummitParticipatingCountries,
                o => o.MapFrom(s => s.AccompanyingCommercialParticipatingCountries)
            );

        CreateMap<SummitHallModel, AccompanyingCommercialHall>().ReverseMap();
        CreateMap<SummitTargetGroupsModel, AccompanyingCommercialTargetGroup>().ReverseMap();
        CreateMap<SummitSponsorsModel, AccompanyingCommercialSponsors>().ReverseMap();
        CreateMap<SummitTargetEntitiesModel, AccompanyingCommercialTargetEntities>().ReverseMap();
        CreateMap<SummitSideEventModel, AccompanyingCommercialSideEvent>().ReverseMap();
        CreateMap<SummitLocalPreviousEventLocationModel, AccompanyingCommercialLocalPreviousEventLocation>()
            .ReverseMap();
        CreateMap<SummitMediaCoverageLevelModel, AccompanyingCommercialMediaCoverageLevel>()
            .IgnoreLookupNavigations()
            .ReverseMap();
        CreateMap<SummitExternalSpeakerModel, AccompanyingCommercialExternalSpeaker>().ReverseMap();
        CreateMap<SummitInternalSpeakerModel, AccompanyingCommercialInternalSpeaker>().ReverseMap();
        CreateMap<AccompanyingCommercialProductModel, AccompanyingCommercialProduct>().ReverseMap();

        CreateMap<SummitParticipatingCountriesModel, AccompanyingCommercialParticipatingCountries>().ReverseMap();
        CreateMap<
            SummitInternationalPreviousEventLocationModel,
            AccompanyingCommercialInternationalPreviousEventLocation
        >()
            .ReverseMap();
        CreateMap<SummitLocalPreviousEventLocationModel, AccompanyingCommercialLocalPreviousEventLocation>()
            .ReverseMap();
        CreateMap<SummitDetailsModel, AccompanyingCommercial>()
            // Halls
            .ForMember(d => d.Halls, o => o.MapFrom(s => s.Halls))
            // Side events / Sponsors / Target entities
            .ForMember(d => d.AccompanyingCommercialSideEvent, o => o.MapFrom(s => s.SummitSideEvent))
            .ForMember(d => d.AccompanyingCommercialSponsors, o => o.MapFrom(s => s.SummitSponsors))
            .ForMember(d => d.AccompanyingCommercialTargetEntities, o => o.MapFrom(s => s.SummitTargetEntities))
            .ForMember(d => d.AccompanyingCommercialTargetGroups, o => o.MapFrom(s => s.SummitTargetGroups))
            // Media coverage / previous locations
            .ForMember(
                d => d.AccompanyingCommercialMediaCoverageLevels,
                o => o.MapFrom(s => s.SummitMediaCoverageLevels)
            )
            .ForMember(
                d => d.AccompanyingCommercialLocalPreviousEventLocation,
                o => o.MapFrom(s => s.SummitLocalPreviousEventLocation)
            )
            .ForMember(
                d => d.AccompanyingCommercialInternationalPreviousEventLocation,
                o => o.MapFrom(s => s.SummitInternationalPreviousEventLocation)
            )
            // Speakers + participating countries
            .ForMember(d => d.AccompanyingCommercialExternalSpeakers, o => o.MapFrom(s => s.SummitExternalSpeaker))
            .ForMember(d => d.AccompanyingCommercialInternalSpeakers, o => o.MapFrom(s => s.SummitInternalSpeaker))
            .ForMember(d => d.AccompanyingCommercialExternalSpeakers, o => o.MapFrom(s => s.SummitExternalSpeaker))
            .ForMember(d => d.AccompanyingCommercialInternalSpeakers, o => o.MapFrom(s => s.SummitInternalSpeaker))
            .ForMember(
                d => d.AccompanyingCommercialParticipatingCountries,
                o => o.MapFrom(s => s.SummitParticipatingCountries)
            )
            .ReverseMap()
            // ---- Reverse direction explicitly ----
            .ForMember(d => d.Halls, o => o.MapFrom(s => s.Halls))
            .ForMember(d => d.SummitSideEvent, o => o.MapFrom(s => s.AccompanyingCommercialSideEvent))
            .ForMember(d => d.SummitSponsors, o => o.MapFrom(s => s.AccompanyingCommercialSponsors))
            .ForMember(d => d.SummitTargetEntities, o => o.MapFrom(s => s.AccompanyingCommercialTargetEntities))
            .ForMember(d => d.SummitTargetGroups, o => o.MapFrom(s => s.AccompanyingCommercialTargetGroups))
            .ForMember(d => d.SummitTargetEntities, o => o.MapFrom(s => s.AccompanyingCommercialTargetEntities))
            .ForMember(d => d.SummitTargetGroups, o => o.MapFrom(s => s.AccompanyingCommercialTargetGroups))
            .ForMember(
                d => d.SummitMediaCoverageLevels,
                o => o.MapFrom(s => s.AccompanyingCommercialMediaCoverageLevels)
            )
            .ForMember(
                d => d.SummitLocalPreviousEventLocation,
                o => o.MapFrom(s => s.AccompanyingCommercialLocalPreviousEventLocation)
            )
            .ForMember(
                d => d.SummitInternationalPreviousEventLocation,
                o => o.MapFrom(s => s.AccompanyingCommercialInternationalPreviousEventLocation)
            )
            .ForMember(d => d.SummitExternalSpeaker, o => o.MapFrom(s => s.AccompanyingCommercialExternalSpeakers))
            .ForMember(d => d.SummitInternalSpeaker, o => o.MapFrom(s => s.AccompanyingCommercialInternalSpeakers))
            .ForMember(d => d.SummitExternalSpeaker, o => o.MapFrom(s => s.AccompanyingCommercialExternalSpeakers))
            .ForMember(d => d.SummitInternalSpeaker, o => o.MapFrom(s => s.AccompanyingCommercialInternalSpeakers))
            .ForMember(
                d => d.SummitParticipatingCountries,
                o => o.MapFrom(s => s.AccompanyingCommercialParticipatingCountries)
            );

        #endregion
        #region AccompanyingCommercial Modification
        CreateMap<AccompanyingCommercialModification, AccompanyingCommercialModificationModel>().ReverseMap(); ////
        CreateMap<AccompanyingCommercialModification, AccompanyingCommercialModificationConcatedModel>().ReverseMap(); ////
        CreateMap<AccompanyingCommercialModification, AccompanyingCommercialModificationCreateModel>().ReverseMap(); ////
        CreateMap<AccompanyingCommercialModification, AccompanyingCommercialModificationPlaceModel>().ReverseMap(); ////
        CreateMap<AccompanyingCommercialModification, SummitDeclarationModel>().ReverseMap(); ////
        CreateMap<AccompanyingCommercialModification, SummitReasonModificationModel>().ReverseMap(); ////
        CreateMap<AccompanyingCommercialModificationHall, AccompanyingCommercialModificationHallModel>().ReverseMap(); ////
        CreateMap<ApplicationInboxRequest, AccompanyingCommercialModificationModel>().ReverseMap(); ////
        CreateMap<AccompanyingCommercialModification, SummitModificationModifiyToggelModel>().ReverseMap(); ////
        CreateMap<AccompanyingCommercialModification, ApplicationRequestResponseModel>().ReverseMap(); ////
        CreateMap<AccompanyingCommercialModification, AccompanyingCommercial>().ReverseMap(); ////
        CreateMap<SummitModificationPlaceModel, AccompanyingCommercialModification>().ReverseMap(); ////
        CreateMap<SummitHallModel, AccompanyingCommercialModificationHall>().ReverseMap();
        CreateMap<SummitDateModel, AccompanyingCommercialModification>().ReverseMap();
        CreateMap<SummitDetailsModel, AccompanyingCommercialDetailsModel>().ReverseMap();

        #endregion
        #endregion

        #region EventManager
        CreateMap<CreateOrUpdateEventManagerModel, EventManager>().ReverseMap();
        CreateMap<EventManagerModel, EventManager>().ReverseMap();
        #endregion

        #region Internship
        CreateMap<InternshipRequestModificationDateModel, Internship>().ReverseMap();
        CreateMap<MeetingRequestModificationPlaceModel, Internship>().ReverseMap();
        CreateMap<CreateInternshipModel, Internship>().ReverseMap();
        CreateMap<InternshipDetailsReadModel, Internship>().ReverseMap();
        CreateMap<InternshipRequirementsCompletionModel, Internship>().ReverseMap();
        CreateMap<MeetingRequestDataModel, Internship>().ReverseMap();
        CreateMap<MeetingRequestOwnerDataModel, Internship>().ReverseMap();
        CreateMap<MeetingHostPlaceModel, Internship>()
            .ForMember(
                x => x.Halls,
                cfg => cfg.MapFrom(src => src.HallIds.Select(hall => new InternshipHall() { FKHallId = hall.FkHallId }))
            )
            .ReverseMap()
            .ForMember(
                x => x.HallIds,
                cfg =>
                    cfg.MapFrom(src =>
                        src.Halls.Select(hall => new MeetingWriteHallModel() { FkHallId = hall.FKHallId })
                    )
            );
        CreateMap<MeetingRequestApprovalModel, Internship>().ReverseMap();
        CreateMap<InternshipDetailsReadModel, Internship>().ReverseMap();
        CreateMap<InternshipReadModel, Internship>()
            .ReverseMap()
            .ForMember(x => x.MeetingRequestDetails, cfg => cfg.MapFrom(src => src));

        CreateMap<InternshipCategoryAndAddressReadModel, Internship>().ReverseMap();
        CreateMap<MeetingRequestDataReadModel, Internship>().ReverseMap();
        CreateMap<MeetingRequestOwnerDataReadModel, Internship>().ReverseMap();
        CreateMap<MeetingHostPlaceReadModel, Internship>().ReverseMap();
        CreateMap<MeetingRequestApprovalReadModel, Internship>().ReverseMap();

        CreateMap<InternshipRequestCategoryAndAddressModel, Internship>()
            .ForMember(
                x => x.InternshipMediaCoverageLevels,
                cfg =>
                    cfg.MapFrom(x =>
                        x.MeetingMediaCoverageLevels.Select(media => new InternshipMediaCoverageLevel()
                        {
                            FkMediaCoverageLevelId = media.FkMediaCoverageLevel,
                        })
                    )
            )
            .ReverseMap()
            .ForMember(
                x => x.MeetingMediaCoverageLevels,
                cfg =>
                    cfg.MapFrom(x =>
                        x.InternshipMediaCoverageLevels.Any()
                            ? x
                                .InternshipMediaCoverageLevels.Select(x => new MeetingMediaCoverageLevelModel()
                                {
                                    FkMediaCoverageLevel = x.FkMediaCoverageLevelId,
                                })
                                .ToList()
                            : new()
                    )
            );
        CreateMap<UpdateInternalMeetingRequestModel, Internship>().ReverseMap();
        CreateMap<UpdateInternalMeetingRequestDateModel, Internship>().ReverseMap();
        CreateMap<UpdateInternalMeetingRequestNameModel, Internship>().ReverseMap();
        #endregion

        #region Internship Modification
        CreateMap<InternshipModificationRequirementsCompletionModel, InternshipModification>()
            .ReverseMap()
            .ForMember(x => x.FKParentId, cfg => cfg.MapFrom(src => src.FkInternshipId))
            .ForMember(x => x.MeetingRequestModificationPlaceModel, cfg => cfg.MapFrom(src => src))
            .ForMember(x => x.MeetingRequestApprovalModel, cfg => cfg.MapFrom(src => src))
            .ForMember(x => x.MeetingRequestModificationReasonModel, cfg => cfg.MapFrom(src => src))
            .ForMember(x => x.MeetingRequestModificationDateModel, cfg => cfg.MapFrom(src => src))
            .ForMember(x => x.MeetingModifyToggle, cfg => cfg.MapFrom(src => src))
            .ForMember(x => x.MeetingRequestDetails, cfg => cfg.MapFrom(src => src));

        CreateMap<InternshipModification, InternshipRequestModificationDateModel>().ReverseMap();
        CreateMap<InternshipRequestModificationDateModel, InternshipModification>().ReverseMap();
        CreateMap<InternshipModificationDetailsReadModel, InternshipModification>().ReverseMap();
        CreateMap<MeetingModifyToggle, InternshipModification>().ReverseMap();
        CreateMap<MeetingRequestApprovalModel, InternshipModification>().ReverseMap();

        CreateMap<MeetingRequestModificationGeneralDataModel, InternshipModification>().ReverseMap();
        CreateMap<MeetingRequestModificationDateModel, InternshipModification>().ReverseMap();
        CreateMap<MeetingRequestModificationPlaceModel, InternshipModification>()
            .ForMember(
                x => x.InternshipModificationHalls,
                cfg =>
                    cfg.MapFrom(x =>
                        x.HallIds.Select(hall => new InternshipModificationHall() { FKHallId = hall.FkHallId })
                    )
            )
            .ReverseMap()
            .ForMember(
                x => x.HallIds,
                cfg =>
                    cfg.MapFrom(src =>
                        src.InternshipModificationHalls.Select(hall => new MeetingWriteHallModel()
                        {
                            FkHallId = hall.FKHallId,
                        })
                    )
            );
        CreateMap<MeetingRequestModificationReasonModel, InternshipModification>().ReverseMap();
        CreateMap<MeetingRequestApprovalModel, InternshipModification>().ReverseMap();
        CreateMap<UpdateInternshipModificationRequest, InternshipModification>().ReverseMap();
        CreateMap<CreateInternshipModificationModel, ApplicationInboxRequest>().ReverseMap();
        CreateMap<UpdateInternalMeetingRequestNameModel, InternshipModification>().ReverseMap();
        CreateMap<UpdateInternalMeetingRequestDateModel, InternshipModification>().ReverseMap();

        #endregion
        #endregion

        #region Accounts
        CreateMap<Speaker, ReadSpeakerModel>().ReverseMap();
        CreateMap<Speaker, WriteSpeakerModel>().ReverseMap();
        CreateMap<ReadSpeakerEventModel, SpeakerEvent>().ReverseMap();
        CreateMap<WriteSpeakerEventModel, SpeakerEvent>().ReverseMap();
        CreateMap<ExternalSpeaker, ExternalSpeakerModel>().ReverseMap();
        CreateMap<HallModel, Hall>().ReverseMap();
        CreateMap<WriteCapabilitiesHeadquarterModel, CapabilitiesHeadquarter>().ReverseMap();
        CreateMap<WriteCapabilitiesHeadquarterAcceptanceModel, CapabilitiesHeadquarter>().ReverseMap();
        CreateMap<WriteCapabilitiesHeadquarterAccountDataModel, CapabilitiesHeadquarter>().ReverseMap();
        CreateMap<WriteCapabilitiesHeadquarterLocationDataModel, CapabilitiesHeadquarter>().ReverseMap();
        CreateMap<WriteCapabilitiesHeadquarterRegistrationDataModel, CapabilitiesHeadquarter>().ReverseMap();
        CreateMap<WriteHallDataModel, CapabilitiesHeadquarter>().ReverseMap();
        CreateMap<HallGalleryModel, HallGallery>().ReverseMap();
        CreateMap<WriteHallModel, Hall>()
            .ForMember(
                dist => dist.HallGalleries,
                cfg => cfg.MapFrom(src => src.HallPhotoIds.Select(x => new HallGallery() { PhotoId = x }))
            )
            .ReverseMap();
        CreateMap<Hall, ReadHallModel>().ReverseMap();

        // CapabilitiesHeadquarter.City is a SubLookup, but ReadCapabilitiesHeadquarterModel.City keeps the
        // LookupModel shape so API consumers still receive city.lookupAr/lookupEn unchanged.
        CreateMap<SubLookup, LookupModel>()
            .ForMember(d => d.LookupAr, o => o.MapFrom(s => s.SubLookupAr))
            .ForMember(d => d.LookupEn, o => o.MapFrom(s => s.SubLookupEn))
            .ReverseMap();

        CreateMap<ReadCapabilitiesHeadquarterModel, CapabilitiesHeadquarter>().ReverseMap();
        CreateMap<CapabilitiesHeadquarter, WriteCapabilitiesHeadquarterDataModel>()
            .ForMember(dest => dest.RegistrationDataModel, opt => opt.MapFrom(src => src))
            .ForMember(dest => dest.LocationDataModel, opt => opt.MapFrom(src => src))
            .ForMember(dest => dest.AccountDataModel, opt => opt.MapFrom(src => src))
            .ForMember(dest => dest.HallsDataModel, opt => opt.MapFrom(src => src))
            .ForMember(dest => dest.AcceptanceDataModel, opt => opt.MapFrom(src => src))
            .ReverseMap();
        CreateMap<WriteGovernmentalModel, Governmental>().ReverseMap();
        CreateMap<ReadGovernmentalModel, Governmental>().ReverseMap();

        #region ProfessionalScientificHealthAssociation
        CreateMap<WriteProfessionalScientificHealthAssociationModel, ProfessionalScientificHealthAssociation>()
            .ReverseMap();
        CreateMap<
            WriteProfessionalScientificHealthAssociationAcceptanceModel,
            ProfessionalScientificHealthAssociation
        >()
            .ReverseMap();
        CreateMap<
            WriteProfessionalScientificHealthAssociationAccountDataModel,
            ProfessionalScientificHealthAssociation
        >()
            .ReverseMap();
        CreateMap<
            WriteProfessionalScientificHealthAssociationLocationDataModel,
            ProfessionalScientificHealthAssociation
        >()
            .ReverseMap();
        CreateMap<
            WriteProfessionalScientificHealthAssociationRegistrationDataModel,
            ProfessionalScientificHealthAssociation
        >()
            .ReverseMap();
        CreateMap<ReadProfessionalScientificHealthAssociationModel, ProfessionalScientificHealthAssociation>()
            .ReverseMap();
        CreateMap<ProfessionalScientificHealthAssociation, WriteProfessionalScientificHealthAssociationDataModel>()
            .ForMember(dest => dest.RegistrationDataModel, opt => opt.MapFrom(src => src))
            .ForMember(dest => dest.LocationDataModel, opt => opt.MapFrom(src => src))
            .ForMember(dest => dest.AccountDataModel, opt => opt.MapFrom(src => src))
            .ForMember(dest => dest.AcceptanceDataModel, opt => opt.MapFrom(src => src))
            .ReverseMap();
        #endregion

        #region CharitableOrganizations
        CreateMap<WriteCharitableOrganizationsModel, CharitableOrganization>().ReverseMap();
        CreateMap<WriteCharitableOrganizationsAcceptanceModel, CharitableOrganization>().ReverseMap();
        CreateMap<WriteCharitableOrganizationsAccountDataModel, CharitableOrganization>().ReverseMap();
        CreateMap<WriteCharitableOrganizationsLocationDataModel, CharitableOrganization>().ReverseMap();
        CreateMap<WriteCharitableOrganizationsRegistrationDataModel, CharitableOrganization>().ReverseMap();
        CreateMap<ReadCharitableOrganizationsModel, CharitableOrganization>().ReverseMap();
        CreateMap<CharitableOrganization, WriteCharitableOrganizationsDataModel>()
            .ForMember(dest => dest.RegistrationDataModel, opt => opt.MapFrom(src => src))
            .ForMember(dest => dest.LocationDataModel, opt => opt.MapFrom(src => src))
            .ForMember(dest => dest.AccountDataModel, opt => opt.MapFrom(src => src))
            .ForMember(dest => dest.AcceptanceDataModel, opt => opt.MapFrom(src => src))
            .ReverseMap();
        #endregion

        #endregion

        #region WorkShopModification


        CreateMap<WorkshopModificationRequirementsCompletionModel, WorkshopModification>()
            .ReverseMap()
            .ForMember(x => x.FKParentId, cfg => cfg.MapFrom(src => src.FkWorkshopId))
            .ForMember(x => x.MeetingRequestModificationPlaceModel, cfg => cfg.MapFrom(src => src))
            .ForMember(x => x.MeetingRequestApprovalModel, cfg => cfg.MapFrom(src => src))
            .ForMember(x => x.MeetingRequestModificationReasonModel, cfg => cfg.MapFrom(src => src))
            .ForMember(x => x.MeetingRequestModificationDateModel, cfg => cfg.MapFrom(src => src))
            .ForMember(x => x.MeetingModifyToggle, cfg => cfg.MapFrom(src => src))
            .ForMember(x => x.MeetingRequestDetails, cfg => cfg.MapFrom(src => src));

        CreateMap<WorkshopModification, WorkshopRequestModificationDateModel>().ReverseMap();
        CreateMap<WorkshopRequestModificationDateModel, WorkshopModification>().ReverseMap();
        CreateMap<WorkshopRequestModificationDateModel, Workshop>().ReverseMap();
        CreateMap<WorkshopModificationDetailsReadModel, WorkshopModification>().ReverseMap();
        CreateMap<MeetingModifyToggle, WorkshopModification>().ReverseMap();
        CreateMap<MeetingRequestApprovalModel, WorkshopModification>().ReverseMap();
        CreateMap<WorkshopModification, ApplicationInboxRequest>().ForMember(d => d.Id, o => o.Ignore());
        CreateMap<UpdateWorkshopModificationModel, ApplicationInboxRequest>().ForMember(d => d.Id, o => o.Ignore());
        CreateMap<UpdateWorkshopModificationRequest, ApplicationInboxRequest>()
            .ForMember(d => d.Id, o => o.Ignore());

        CreateMap<CapabilitiesHeadquarter, ApplicationInboxRequest>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.HostPlaceAr, o => o.MapFrom(s => s.NameAr))
            .ForMember(d => d.HostPlaceEn, o => o.MapFrom(s => s.NameEn));

        CreateMap<LookUp, ApplicationInboxRequest>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.CityAr, o => o.MapFrom(s => s.LookupAr))
            .ForMember(d => d.CityEn, o => o.MapFrom(s => s.LookupEn));
        CreateMap<LinkedAccount, ApplicationInboxRequest>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.EntityAr, o => o.MapFrom(s => s.EntityType == null ? null : s.EntityType.NameAr))
            .ForMember(d => d.EntityEn, o => o.MapFrom(s => s.EntityType == null ? null : s.EntityType.Name));
        CreateMap<MeetingRequestModificationPlaceModel, WorkshopModification>()
            .ForMember(
                x => x.WorkshopModificationHalls,
                cfg =>
                    cfg.MapFrom(x =>
                        x.HallIds.Select(hall => new WorkshopModificationHall() { FKHallId = hall.FkHallId })
                    )
            )
            .ReverseMap()
            .ForMember(
                x => x.HallIds,
                cfg =>
                    cfg.MapFrom(src =>
                        src.WorkshopModificationHalls.Select(hall => new MeetingWriteHallModel()
                        {
                            FkHallId = hall.FKHallId,
                        })
                    )
            );

        CreateMap<MeetingRequestModificationGeneralDataModel, WorkshopModification>()
            .ForMember(d => d.FkWorkshopId, o => o.MapFrom(s => s.FKParentId))
            .ReverseMap();

        CreateMap<MeetingRequestModificationReasonModel, WorkshopModification>().ReverseMap();

        CreateMap<CreateWorkshopModificationModel, ApplicationInboxRequest>().ForMember(d => d.Id, opt => opt.Ignore());

        CreateMap<CreateWorkshopModificationModel, WorkshopModification>()
            .ReverseMap()
            .ForMember(x => x.FKParentId, cfg => cfg.MapFrom(src => src.FkWorkshopId));
        CreateMap<MeetingRequestModificationPlaceModel, ApplicationInboxRequest>();

        CreateMap<MeetingModificationReadModel, WorkshopModification>().ReverseMap();
        CreateMap<UpdateWorkshopModificationRequest, WorkshopModification>().ReverseMap();
        CreateMap<UpdateWorkshopModificationModel, WorkshopModification>().ReverseMap();

        // 1) Leaf maps (these are safe to ReverseMap if same props)
        CreateMap<Invoice, InvoiceModel>().ReverseMap();
        CreateMap<InvoiceModel, Invoice>().ReverseMap();
        CreateMap<WorkshopModificationHall, WorkshopHallSummaryReadModel>()
            .ForMember(d => d.HallNameAr, o => o.MapFrom(s => s.Hall.NameAr))
            .ForMember(d => d.HallName, o => o.MapFrom(s => s.Hall.NameEn))
            .ForMember(d => d.Capacity, o => o.MapFrom(s => s.Hall.Capacity));

        // 2) Entity -> Modification model (ReverseMap + ONLY fixes)
        CreateMap<WorkshopModification, MeetingModificationReadModel>()
            // fix typo mismatch
            //.ForMember(d => d.EditResone, o => o.MapFrom(s => s.EditReason))
            // entity lookup types -> model lookup types (must be explicit)
            .ForMember(
                d => d.City,
                o =>
                    o.MapFrom(s => new SubLookupModel
                    {
                        SubLookupAr = s.City != null ? s.City.SubLookupAr : null,
                        SubLookupEn = s.City != null ? s.City.SubLookupEn : null,
                    })
            )
            .ForMember(
                d => d.Region,
                o =>
                    o.MapFrom(s => new LookupModel
                    {
                        LookupAr = s.Region != null ? s.Region.LookupAr : null,
                        LookupEn = s.Region != null ? s.Region.LookupEn : null,
                    })
            )
            .ForMember(
                d => d.LocationCategory,
                o =>
                    o.MapFrom(s => new LookupModel
                    {
                        LookupAr = s.LocationCategory != null ? s.LocationCategory.NameAr : null,
                        LookupEn = s.LocationCategory != null ? s.LocationCategory.Name : null,
                    })
            )
            .ForMember(
                d => d.Location,
                o =>
                    o.MapFrom(s => new CapabilitiesHeadquarter
                    {
                        NameAr = s.Location != null ? s.Location.NameAr : null,
                        NameEn = s.Location != null ? s.Location.NameEn : null,
                    })
            )
            // Inbox/Invoice/etc are NOT in entity graph => ignore (you fill them in repo)
            .ForMember(d => d.EmployeeNameAr, o => o.Ignore())
            .ForMember(d => d.EmployeeName, o => o.Ignore())
            .ForMember(d => d.StatusNameAr, o => o.Ignore())
            .ForMember(d => d.StatusName, o => o.Ignore())
            .ForMember(d => d.StatusId, o => o.Ignore())
            .ForMember(d => d.ServiceNameAr, o => o.Ignore())
            .ForMember(d => d.ServiceName, o => o.Ignore())
            .ForMember(d => d.BaseStatusName, o => o.Ignore())
            .ForMember(d => d.BaseStatusNameAr, o => o.Ignore())
            .ForMember(d => d.ApplicationInbox, o => o.Ignore())
            .ForMember(d => d.Invoice, o => o.Ignore())
            .ForMember(d => d.Halls, o => o.Ignore())
            .ReverseMap();
        // reverse typo fix
        //.ForMember(d => d.EditReason, o => o.MapFrom(s => s.EditResone));

        // 3) Entity -> BaseRequest (must use ForPath; ReverseMap not meaningful)
        CreateMap<
            WorkshopModification,
            core.Models.Services.Meetings.Workshops.Modification.ReadModels.ModificationBaseRequestReadModel
        >()
            .ForMember(d => d.RequestNumber, o => o.MapFrom(s => s.RequestNumber))
            .ForMember(d => d.LicenceNumber, o => o.MapFrom(s => s.Workshop.LicenceNumber))
            // applicant from deep navigation (AutoMapper must be told)
            .ForMember(d => d.ApplicantSSN, o => o.MapFrom(s => s.Workshop.LinkedAccount.Company.SSN))
            .ForMember(d => d.ApplicantBirthDate, o => o.MapFrom(s => s.Workshop.LinkedAccount.UserProfile.BirthDate))
            .ForMember(d => d.ApplicantSSN, o => o.MapFrom(s => s.Workshop.LinkedAccount.Company.SSN))
            .ForMember(d => d.ApplicantBirthDate, o => o.MapFrom(s => s.Workshop.LinkedAccount.UserProfile.BirthDate))
            .ForMember(d => d.ApplicantSSN, o => o.MapFrom(s => s.Workshop.LinkedAccount.Company.SSN))
            .ForMember(d => d.ApplicantBirthDate, o => o.MapFrom(s => s.Workshop.LinkedAccount.UserProfile.BirthDate))
            .ForMember(d => d.ApplicantSSN, o => o.MapFrom(s => s.Workshop.LinkedAccount.Company.SSN))
            .ForMember(d => d.ApplicantBirthDate, o => o.MapFrom(s => s.Workshop.LinkedAccount.UserProfile.BirthDate))
            .ForMember(
                d => d.ApplicantNationalityAr,
                o => o.MapFrom(s => s.Workshop.LinkedAccount.UserProfile.Nationality.LookupAr)
            )
            .ForMember(
                d => d.ApplicantNationality,
                o => o.MapFrom(s => s.Workshop.LinkedAccount.UserProfile.Nationality.LookupEn)
            )
            .ForMember(d => d.ApplicantPhoneNumber, o => o.MapFrom(s => s.Workshop.PhoneNumber))
            .ForMember(d => d.ApplicantEmail, o => o.MapFrom(s => s.Workshop.Email))
            .ForMember(
                d => d.ApplicantEducationLevelAr,
                o => o.MapFrom(s => s.Workshop.EventManager.EducationLevel.LookupAr)
            )
            .ForMember(
                d => d.ApplicantEducationLevel,
                o => o.MapFrom(s => s.Workshop.EventManager.EducationLevel.LookupEn)
            )
            .ForMember(d => d.ApplicantGenderAr, o => o.MapFrom(s => s.Workshop.EventManager.Gander.NameAr))
            .ForMember(d => d.ApplicantGender, o => o.MapFrom(s => s.Workshop.EventManager.Gander.Name))
            // original workshop
            .ForMember(d => d.CreationDate, o => o.MapFrom(s => s.Workshop.CreationDate))
            .ForMember(d => d.CityNameAr, o => o.MapFrom(s => s.Workshop.City.SubLookupAr))
            .ForMember(d => d.CityName, o => o.MapFrom(s => s.Workshop.City.SubLookupEn))
            .ForMember(d => d.LocationNameAr, o => o.MapFrom(s => s.Workshop.Location.NameAr))
            .ForMember(d => d.LocalAttendeesNumber, o => o.MapFrom(s => s.Workshop.LocalAttendeesNumber))
            .ForMember(d => d.Region, o => o.MapFrom(s => s.Workshop.Region.LookupEn))
            .ForMember(d => d.ServiceNameAr, o => o.MapFrom(s => s.Workshop.Service.NameAr))
            .ForMember(d => d.ServiceName, o => o.MapFrom(s => s.Workshop.Service.Name))
            .ForMember(d => d.EntityTypeNameAr, o => o.MapFrom(s => s.Workshop.LinkedAccount.EntityType.NameAr))
            .ForMember(d => d.EntityTypeName, o => o.MapFrom(s => s.Workshop.LinkedAccount.EntityType.Name))
            .ForMember(d => d.OwnerName, o => o.MapFrom(s => s.Workshop.OwnerName))
            .ForMember(d => d.LocalAttendeesNumber, o => o.MapFrom(s => s.Workshop.LocalAttendeesNumber))
            .ForMember(d => d.LocalAttendeesNumber, o => o.MapFrom(s => s.Workshop.LocalAttendeesNumber))
            .ForMember(
                d => d.InternationalAttendeesNumber,
                o => o.MapFrom(s => s.Workshop.InternationalAttendeesNumber)
            )
            // Inbox + Invoice come from other tables => ignore
            .ForMember(d => d.ApplicationNumber, o => o.Ignore())
            .ForMember(d => d.MeetingRequestStatusNameAr, o => o.Ignore())
            .ForMember(d => d.MeetingRequestStatusName, o => o.Ignore())
            .ForMember(d => d.Invoice, o => o.Ignore());

        // 4) Summary model: build children via maps
        CreateMap<WorkshopModification, WorkshopModificationSummaryReadModel>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.Id))
            .ForMember(d => d.RequestNumber, o => o.MapFrom(s => s.RequestNumber))
            .ForMember(d => d.LicenceNumber, o => o.MapFrom(s => s.Workshop.LicenceNumber))
            .ForMember(d => d.BaseRequest, o => o.MapFrom(s => s))
            .ForMember(d => d.Modification, o => o.MapFrom(s => s));

        CreateMap<MeetingRequestApprovalModel, WorkshopModification>().ReverseMap();
        CreateMap<MeetingRequestApprovalModel, ApplicationInboxRequest>().ReverseMap();
        CreateMap<MeetingRequestModificationDateModel, WorkshopModification>().ReverseMap();
        CreateMap<
            Workshop,
            core.Models.Services.Meetings.Workshops.Modification.ReadModels.UpdateEmployeeModification
        >()
            // --- Dates ---
            .ForMember(d => d.IssueDateGregorian, o => o.MapFrom(s => s.IssueDateGregorian))
            .ForMember(d => d.DueDateGregorian, o => o.MapFrom(s => s.DueDateGregorian))
            .ForMember(d => d.IssueAppointment, o => o.MapFrom(s => s.IssueAppointment))
            .ForMember(d => d.DueAppointment, o => o.MapFrom(s => s.DueAppointment))
            // --- Venue IDs ---
            .ForMember(d => d.FKRegionId, o => o.MapFrom(s => s.FKRegionId))
            .ForMember(d => d.FKCityId, o => o.MapFrom(s => s.FKCityId))
            .ForMember(d => d.FKLocationCategoryId, o => o.MapFrom(s => s.FKLocationCategoryId))
            .ForMember(d => d.FKLocationId, o => o.MapFrom(s => s.FKLocationId))
            .ForMember(d => d.DisplayAreasCount, o => o.MapFrom(s => s.NumberRegions))
            .ForMember(d => d.RentedArea, o => o.MapFrom(s => s.AmountOfRentedArea))
            // --- Halls ---
            .ForMember(d => d.HallIds, o => o.MapFrom(s => s.Halls.Select(h => h.FKHallId).ToList()))
            // --- Misc / Descriptive ---
            .ForMember(d => d.NumberRegions, o => o.MapFrom(s => (int?)s.NumberRegions))
            .ForMember(d => d.HostPlaceAr, o => o.MapFrom(s => s.Location.NameAr))
            .ForMember(d => d.HostPlaceEn, o => o.MapFrom(s => s.Location.NameEn))
            .ForMember(d => d.EntityShortName, o => o.MapFrom(s => s.ShortName))
            .ForMember(d => d.EntityNameAr, o => o.MapFrom(s => s.NameAr))
            .ForMember(d => d.EntityNameEn, o => o.MapFrom(s => s.NameEn))
            // --- Files ---
            .ForMember(d => d.MunicipalApprovalUrl, o => o.MapFrom(s => s.AttachmentUrl));

        // --- Ignored UI-only properties ---
        //.ForMember(d => d.IssueDateHijri, o => o.Ignore())
        //.ForMember(d => d.DueDateHijri, o => o.Ignore())
        //.ForMember(d => d.LocationNameId, o => o.Ignore())
        //.ForMember(d => d.EventLocationArea, o => o.Ignore())
        //.ForMember(d => d.HallIdToAdd, o => o.Ignore())
        //.ForMember(d => d.RegionText, o => o.Ignore())
        //.ForMember(d => d.CityText, o => o.Ignore())
        //.ForMember(d => d.DistrictText, o => o.Ignore())
        //.ForMember(d => d.StreetText, o => o.Ignore())
        //.ForMember(d => d.PlaceDescription, o => o.Ignore())
        //.ForMember(d => d.GeoLink, o => o.Ignore())
        //.ForMember(d => d.EngineeringPlanUrl, o => o.Ignore())
        //.ForMember(d => d.LocationTypeId, o => o.Ignore())
        //.ForMember(d => d.LocationTypeName, o => o.Ignore())
        //.ForMember(d => d.IsPermanent, o => o.Ignore());

        #endregion

        #region lecture
        CreateMap<MeetingRequestModificationDateModel, Lecture>().ReverseMap();
        CreateMap<ApplicationInboxRequest, Lecture>().ReverseMap();
        CreateMap<MeetingRequestApprovalModel, Lecture>().ReverseMap();
        CreateMap<MeetingRequestDataModel, Lecture>().ReverseMap();
        CreateMap<MeetingHostPlaceModel, Lecture>().ReverseMap();
        CreateMap<MeetingRequestOwnerDataModel, Lecture>().ReverseMap();
        CreateMap<ExternalSpeakerModel, Lecture>().ReverseMap();
        CreateMap<ExternalSpeakerModel, LookUp>().ReverseMap();
        CreateMap<MeetingRequestCategoryAndAddressModel, Lecture>()
            .ForMember(
                x => x.LectureMediaCoverageLevels,
                cfg =>
                    cfg.MapFrom(x =>
                        x.MeetingMediaCoverageLevels.Select(media => new LectureMediaCoverageLevel()
                        {
                            FkMediaCoverageLevelId = media.FkMediaCoverageLevel,
                        })
                    )
            )
            .ReverseMap()
            .ForMember(
                x => x.MeetingMediaCoverageLevels,
                cfg =>
                    cfg.MapFrom(x =>
                        x.LectureMediaCoverageLevels.Any()
                            ? x
                                .LectureMediaCoverageLevels.Select(x => new MeetingMediaCoverageLevelModel()
                                {
                                    FkMediaCoverageLevel = x.FkMediaCoverageLevelId,
                                })
                                .ToList()
                            : new()
                    )
            );
        ;
        CreateMap<ExternalSpeakerModel, ExternalSpeaker>()
            .ForMember(d => d.FkNationalityId, o => o.MapFrom(s => s.FkNationalityId))
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.Nationality, o => o.Ignore())
            .ForMember(d => d.DocumentType, o => o.Ignore())
            .ForMember(d => d.FkCountryId, o => o.MapFrom(s => s.FkCountryId))
            .ReverseMap()
            .ForMember(d => d.FkDocumentTypeId, o => o.MapFrom(s => s.FkDocumentTypeId))
            .ForMember(d => d.FkCountryId, o => o.MapFrom(s => s.FkCountryId));

        CreateMap<ServiceAttachmentModel, Lecture>().ReverseMap();
        CreateMap<Lecture, MeetingHostPlaceReadModel>().ReverseMap();
        CreateMap<CreateLectureModel, Lecture>().ReverseMap();
        CreateMap<Lecture, MeetingRequestDataReadModel>().ReverseMap();
        CreateMap<MeetingRequestDetailsReadModel, Lecture>().ReverseMap();
        CreateMap<LectureRequirementsCompletionModel, Lecture>().ReverseMap();

        CreateMap<LectureReadModel, Lecture>()
            .ReverseMap()
            .ForMember(x => x.MeetingRequestDetails, cfg => cfg.MapFrom(src => src));
        CreateMap<MeetingRequestOwnerDataReadModel, Lecture>().ReverseMap();
        CreateMap<MeetingRequestApprovalReadModel, Lecture>().ReverseMap();
        CreateMap<MeetingRequestCategoryAndAddressReadModel, Lecture>().ReverseMap();

        #endregion

        #region LectureModification

        CreateMap<LectureModificationRequirementsCompletionModel, LectureModification>()
            .ReverseMap()
            .ForMember(x => x.FKParentId, cfg => cfg.MapFrom(src => src.FkLectureId))
            .ForMember(x => x.MeetingRequestModificationPlaceModel, cfg => cfg.MapFrom(src => src))
            .ForMember(x => x.MeetingRequestApprovalModel, cfg => cfg.MapFrom(src => src))
            .ForMember(x => x.MeetingRequestModificationReasonModel, cfg => cfg.MapFrom(src => src))
            .ForMember(x => x.MeetingRequestModificationDateModel, cfg => cfg.MapFrom(src => src))
            .ForMember(x => x.MeetingModifyToggle, cfg => cfg.MapFrom(src => src))
            .ForMember(x => x.MeetingRequestDetails, cfg => cfg.MapFrom(src => src));

        CreateMap<LectureModification, WorkshopRequestModificationDateModel>().ReverseMap();
        CreateMap<MeetingRequestModificationDateModel, LectureModification>().ReverseMap();
        CreateMap<MeetingModificationDetailsReadModel, LectureModification>().ReverseMap();
        CreateMap<MeetingModifyToggle, LectureModification>().ReverseMap();
        CreateMap<MeetingRequestApprovalModel, LectureModification>().ReverseMap();

        CreateMap<LectureModification, ApplicationInboxRequest>().ForMember(d => d.Id, o => o.Ignore());
        CreateMap<UpdateLectureModificationRequest, ApplicationInboxRequest>()
            .ForMember(d => d.Id, o => o.Ignore());
        CreateMap<UpdateLectureModificationModel, ApplicationInboxRequest>().ForMember(d => d.Id, o => o.Ignore());

        CreateMap<MeetingRequestModificationPlaceModel, LectureModification>()
            .ForMember(
                x => x.LectureModificationHalls,
                cfg =>
                    cfg.MapFrom(x =>
                        x.HallIds.Select(hall => new LectureModificationHall() { FKHallId = hall.FkHallId })
                    )
            )
            .ReverseMap()
            .ForMember(
                x => x.HallIds,
                cfg =>
                    cfg.MapFrom(src =>
                        src.LectureModificationHalls.Select(hall => new MeetingWriteHallModel()
                        {
                            FkHallId = hall.FKHallId,
                        })
                    )
            );

        CreateMap<MeetingRequestModificationGeneralDataModel, LectureModification>()
            .ForMember(d => d.FkLectureId, o => o.MapFrom(s => s.FKParentId))
            .ReverseMap();

        CreateMap<MeetingRequestModificationReasonModel, LectureModification>().ReverseMap();

        CreateMap<CreateLectureModificationModel, ApplicationInboxRequest>().ForMember(d => d.Id, opt => opt.Ignore());

        CreateMap<MeetingModificationReadModel, LectureModification>().ReverseMap();
        CreateMap<UpdateWorkshopModificationRequest, LectureModification>().ReverseMap();
        CreateMap<UpdateWorkshopModificationModel, LectureModification>().ReverseMap();

        // 2) Entity -> Modification model (ReverseMap + ONLY fixes)
        CreateMap<LectureModification, MeetingModificationReadModel>()
            // fix typo mismatch
            //.ForMember(d => d.EditResone, o => o.MapFrom(s => s.EditReason))
            // entity lookup types -> model lookup types (must be explicit)
            .ForMember(
                d => d.City,
                o =>
                    o.MapFrom(s => new SubLookupModel
                    {
                        SubLookupAr = s.City != null ? s.City.SubLookupAr : null,
                        SubLookupEn = s.City != null ? s.City.SubLookupEn : null,
                    })
            )
            .ForMember(
                d => d.Region,
                o =>
                    o.MapFrom(s => new LookupModel
                    {
                        LookupAr = s.Region != null ? s.Region.LookupAr : null,
                        LookupEn = s.Region != null ? s.Region.LookupEn : null,
                    })
            )
            .ForMember(
                d => d.LocationCategory,
                o =>
                    o.MapFrom(s => new LookupModel
                    {
                        LookupAr = s.LocationCategory != null ? s.LocationCategory.NameAr : null,
                        LookupEn = s.LocationCategory != null ? s.LocationCategory.Name : null,
                    })
            )
            .ForMember(
                d => d.Location,
                o =>
                    o.MapFrom(s => new CapabilitiesHeadquarter
                    {
                        NameAr = s.Location != null ? s.Location.NameAr : null,
                        NameEn = s.Location != null ? s.Location.NameEn : null,
                    })
            )
            // Inbox/Invoice/etc are NOT in entity graph => ignore (you fill them in repo)
            .ForMember(d => d.EmployeeNameAr, o => o.Ignore())
            .ForMember(d => d.EmployeeName, o => o.Ignore())
            .ForMember(d => d.StatusNameAr, o => o.Ignore())
            .ForMember(d => d.StatusName, o => o.Ignore())
            .ForMember(d => d.StatusId, o => o.Ignore())
            .ForMember(d => d.ServiceNameAr, o => o.Ignore())
            .ForMember(d => d.ServiceName, o => o.Ignore())
            .ForMember(d => d.BaseStatusName, o => o.Ignore())
            .ForMember(d => d.BaseStatusNameAr, o => o.Ignore())
            .ForMember(d => d.ApplicationInbox, o => o.Ignore())
            .ForMember(d => d.Invoice, o => o.Ignore())
            .ForMember(d => d.Halls, o => o.Ignore())
            .ReverseMap();
        // reverse typo fix
        //.ForMember(d => d.EditReason, o => o.MapFrom(s => s.EditResone));

        // 3) Entity -> BaseRequest (must use ForPath; ReverseMap not meaningful)
        CreateMap<
            LectureModification,
            core.Models.Services.Meetings.Lectures.Modification.ReadModels.ModificationBaseRequestReadModel
        >()
            .ForMember(d => d.RequestNumber, o => o.MapFrom(s => s.RequestNumber))
            .ForMember(d => d.LicenceNumber, o => o.MapFrom(s => s.Lecture.LicenceNumber))
            // applicant from deep navigation (AutoMapper must be told)
            .ForMember(d => d.ApplicantSSN, o => o.MapFrom(s => s.Lecture.LinkedAccount.Company.SSN))
            .ForMember(d => d.ApplicantBirthDate, o => o.MapFrom(s => s.Lecture.LinkedAccount.UserProfile.BirthDate))
            .ForMember(d => d.ApplicantSSN, o => o.MapFrom(s => s.Lecture.LinkedAccount.Company.SSN))
            .ForMember(d => d.ApplicantBirthDate, o => o.MapFrom(s => s.Lecture.LinkedAccount.UserProfile.BirthDate))
            .ForMember(d => d.ApplicantSSN, o => o.MapFrom(s => s.Lecture.LinkedAccount.Company.SSN))
            .ForMember(d => d.ApplicantBirthDate, o => o.MapFrom(s => s.Lecture.LinkedAccount.UserProfile.BirthDate))
            .ForMember(d => d.ApplicantSSN, o => o.MapFrom(s => s.Lecture.LinkedAccount.Company.SSN))
            .ForMember(d => d.ApplicantBirthDate, o => o.MapFrom(s => s.Lecture.LinkedAccount.UserProfile.BirthDate))
            .ForMember(
                d => d.ApplicantNationalityAr,
                o => o.MapFrom(s => s.Lecture.LinkedAccount.UserProfile.Nationality.LookupAr)
            )
            .ForMember(
                d => d.ApplicantNationality,
                o => o.MapFrom(s => s.Lecture.LinkedAccount.UserProfile.Nationality.LookupEn)
            )
            .ForMember(d => d.ApplicantPhoneNumber, o => o.MapFrom(s => s.Lecture.PhoneNumber))
            .ForMember(d => d.ApplicantEmail, o => o.MapFrom(s => s.Lecture.Email))
            .ForMember(
                d => d.ApplicantEducationLevelAr,
                o => o.MapFrom(s => s.Lecture.EventManager.EducationLevel.LookupAr)
            )
            .ForMember(
                d => d.ApplicantEducationLevel,
                o => o.MapFrom(s => s.Lecture.EventManager.EducationLevel.LookupEn)
            )
            .ForMember(d => d.ApplicantGenderAr, o => o.MapFrom(s => s.Lecture.EventManager.Gander.NameAr))
            .ForMember(d => d.ApplicantGender, o => o.MapFrom(s => s.Lecture.EventManager.Gander.Name))
            // original workshop
            .ForMember(d => d.CreationDate, o => o.MapFrom(s => s.Lecture.CreationDate))
            .ForMember(d => d.CityNameAr, o => o.MapFrom(s => s.Lecture.City.SubLookupAr))
            .ForMember(d => d.CityName, o => o.MapFrom(s => s.Lecture.City.SubLookupEn))
            .ForMember(d => d.LocationNameAr, o => o.MapFrom(s => s.Lecture.Location.NameAr))
            .ForMember(d => d.LocalAttendeesNumber, o => o.MapFrom(s => s.Lecture.LocalAttendeesNumber))
            .ForMember(d => d.Region, o => o.MapFrom(s => s.Lecture.Region.LookupEn))
            .ForMember(d => d.ServiceNameAr, o => o.MapFrom(s => s.Lecture.Service.NameAr))
            .ForMember(d => d.ServiceName, o => o.MapFrom(s => s.Lecture.Service.Name))
            .ForMember(d => d.EntityTypeNameAr, o => o.MapFrom(s => s.Lecture.LinkedAccount.EntityType.NameAr))
            .ForMember(d => d.EntityTypeName, o => o.MapFrom(s => s.Lecture.LinkedAccount.EntityType.Name))
            .ForMember(d => d.OwnerName, o => o.MapFrom(s => s.Lecture.OwnerName))
            .ForMember(d => d.LocalAttendeesNumber, o => o.MapFrom(s => s.Lecture.LocalAttendeesNumber))
            .ForMember(d => d.InternationalAttendeesNumber, o => o.MapFrom(s => s.Lecture.InternationalAttendeesNumber))
            // Inbox + Invoice come from other tables => ignore
            .ForMember(d => d.ApplicationNumber, o => o.Ignore())
            //.ForMember(d => d.MeetingRequestStatusNameAr, o => o.Ignore())
            //.ForMember(d => d.MeetingRequestStatusName, o => o.Ignore())
            .ForMember(d => d.Invoice, o => o.Ignore());

        // 4) Summary model: build children via maps
        CreateMap<LectureModification, LectureModificationSummaryReadModel>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.Id))
            .ForMember(d => d.RequestNumber, o => o.MapFrom(s => s.RequestNumber))
            .ForMember(d => d.LicenceNumber, o => o.MapFrom(s => s.Lecture.LicenceNumber))
            .ForMember(d => d.BaseRequest, o => o.MapFrom(s => s))
            .ForMember(d => d.Modification, o => o.MapFrom(s => s));

        CreateMap<MeetingRequestApprovalModel, LectureModification>().ReverseMap();
        CreateMap<MeetingRequestApprovalModel, ApplicationInboxRequest>().ReverseMap();
        CreateMap<MeetingRequestModificationDateModel, LectureModification>().ReverseMap();
        CreateMap<Lecture, core.Models.Services.Meetings.Lectures.Modification.ReadModels.UpdateEmployeeModification>()
            // --- Dates ---
            // --- Venue IDs ---
            .ForMember(d => d.FKRegionId, o => o.MapFrom(s => s.FKRegionId))
            .ForMember(d => d.FKCityId, o => o.MapFrom(s => s.FKCityId))
            .ForMember(d => d.FKLocationCategoryId, o => o.MapFrom(s => s.FKLocationCategoryId))
            .ForMember(d => d.FKLocationId, o => o.MapFrom(s => s.FKLocationId))
            .ForMember(d => d.DisplayAreasCount, o => o.MapFrom(s => s.NumberRegions))
            .ForMember(d => d.RentedArea, o => o.MapFrom(s => s.AmountOfRentedArea))
            // --- Halls ---
            .ForMember(d => d.HallIds, o => o.MapFrom(s => s.Halls.Select(h => h.FKHallId).ToList()))
            // --- Misc / Descriptive ---
            .ForMember(d => d.NumberRegions, o => o.MapFrom(s => (int?)s.NumberRegions))
            .ForMember(d => d.HostPlaceAr, o => o.MapFrom(s => s.Location.NameAr))
            .ForMember(d => d.HostPlaceEn, o => o.MapFrom(s => s.Location.NameEn))
            .ForMember(d => d.EntityShortName, o => o.MapFrom(s => s.ShortName))
            .ForMember(d => d.EntityNameAr, o => o.MapFrom(s => s.NameAr))
            .ForMember(d => d.EntityNameEn, o => o.MapFrom(s => s.NameEn))
            // --- Files ---
            .ForMember(d => d.MunicipalApprovalUrl, o => o.MapFrom(s => s.AttachmentUrl));
        CreateMap<Lecture, MeetingRequestModificationPlaceModel>();
        CreateMap<Lecture, MeetingRequestModificationDateModel>();

        #endregion
        #region cancellation
        CreateMap<MeetingRequestApprovalModel, CancellationRequest>()
            .ForMember(d => d.ConditionsAndTermsApproval, o => o.MapFrom(s => s.ConditionsAndTermsApproval))
            .ForMember(d => d.FinancialFeesApproval, o => o.MapFrom(s => s.FinancialFeesApproval))
            .ForMember(d => d.InformationCorrectApproval, o => o.MapFrom(s => s.InformationCorrectApproval));
        CreateMap<CancellationReadModel, CancellationRequest>().ReverseMap();
        #endregion

        #region Visa Attestation
        CreateMap<VisaAttestationModel, VisaAttestationRequest>().ReverseMap();
        CreateMap<VisaAttestationDetailsReadModel, VisaAttestationRequest>().ReverseMap();
        CreateMap<VisaAttestationRequestApprovalModel, VisaAttestationRequest>().ReverseMap();

        #endregion

        #region Services Calender
        CreateMap<ServicesCalenderModel, ServicesCalender>().ReverseMap();

        #endregion

        #region ApplicationInbox
        CreateMap<ApplicationInboxRequest, ApplicantInboxRequestModel>()
            .ForMember(
                x => x.RequestAssigneeNameAr,
                cfg =>
                    cfg.MapFrom(
                        (src) =>
                            src.GeneralManagerNameAr != null ? src.GeneralManagerNameAr
                            : src.ManagerLicenceNameAr != null ? src.ManagerLicenceNameAr
                            : src.EmployeeNameAr != null ? src.EmployeeNameAr
                            : "-"
                    )
            )
            .ForMember(
                x => x.RequestAssigneeName,
                cfg =>
                    cfg.MapFrom(src =>
                        src.GeneralManagerNameEn != null ? src.GeneralManagerNameEn
                        : src.ManagerLicenceNameEn != null ? src.ManagerLicenceNameEn
                        : src.EmployeeNameEn != null ? src.EmployeeNameEn
                        : "-"
                    )
            )
            .ReverseMap()
            .ForMember(d => d.Service, o => o.Ignore())
            .ForMember(d => d.Status, o => o.Ignore())
            .ForMember(d => d.Process, o => o.Ignore())
            .ForMember(d => d.Company, o => o.Ignore())
            .ForMember(d => d.CurrentAssigneeUser, o => o.Ignore())
            .ForMember(d => d.City, o => o.Ignore())
            .ForMember(d => d.Region, o => o.Ignore())
            .ForMember(d => d.HostPlace, o => o.Ignore())
            .ForMember(d => d.CreationUser, o => o.Ignore())
            .ForMember(d => d.LastUpdateUser, o => o.Ignore());
        CreateMap<ReplyMessage, ReplyMessageModel>();
        CreateMap<ApplicationRequestResponseModel, ApplicationInboxRequest>().ReverseMap();
        CreateMap<ApplicationRequestResponseModel, Workshop>().ReverseMap();
        CreateMap<ApplicationRequestResponseModel, WorkshopModification>().ReverseMap();
        CreateMap<ApplicationRequestResponseModel, Informative>().ReverseMap();
        CreateMap<ApplicationRequestResponseModel, InformativeModification>().ReverseMap();

        #endregion
        #region RequestActinLogs

        CreateMap<RequestActionLog, RequestActionLogModel>().ReverseMap();

        CreateMap<RequestActionLog, RequestActionLogModel>()
            .ForMember(
                d => d.CreationUser,
                opt => opt.MapFrom(s => s.CreationUser != null ? s.CreationUser.Profile : null)
            );

        CreateMap<UserProfile, RequestActionLogUser>();

        #endregion

        #region Exhibitin modification

        #region Informative Modification
        CreateMap<InformativeModificationModel, InformativeModification>().ReverseMap();
        CreateMap<InformativeModificationConcatedModel, InformativeModification>().ReverseMap();
        CreateMap<InformativeModificationCreateModel, InformativeModification>().ReverseMap();
        CreateMap<InformativeModificationPlaceModel, InformativeModification>().ReverseMap();
        CreateMap<ExhibitionDeclarationModel, InformativeModification>().ReverseMap();
        CreateMap<ExhibitionReasonModificationModel, InformativeModification>().ReverseMap();
        CreateMap<FlatInformativeDraft, InformativeModificationModel>().ReverseMap();
        CreateMap<InformativeDateModel, InformativeModification>().ReverseMap();
        CreateMap<InformativeModificationHallModel, InformativeModificationHall>().ReverseMap();
        CreateMap<InformativeModificationModel, ApplicationInboxRequest>().ReverseMap();
        CreateMap<InformativeModificationModifiyToggelModel, InformativeModification>().ReverseMap();
        CreateMap<ApplicationRequestResponseModel, InformativeModification>().ReverseMap();
        CreateMap<Informative, InformativeModification>().ReverseMap();
        CreateMap<FlatInformativeDraft, InformativeModification>().ReverseMap();
        CreateMap<InformativeModification, InformativeModificationReadModel>();

        #endregion

        #region Commercial Modification
        CreateMap<CommercialModification, CommercialModificationReadModel>();
        CreateMap<CommercialModificationModel, CommercialModification>().ReverseMap();
        CreateMap<CommercialModificationConcatedModel, CommercialModification>().ReverseMap();
        CreateMap<CommercialModificationCreateModel, CommercialModification>().ReverseMap();
        CreateMap<CommercialModificationPlaceModel, CommercialModification>().ReverseMap();
        CreateMap<ExhibitionDeclarationModel, CommercialModification>().ReverseMap();
        CreateMap<ExhibitionReasonModificationModel, CommercialModification>().ReverseMap();
        CreateMap<FlatCommercialDraft, CommercialModificationModel>().ReverseMap();
        CreateMap<CommercialDateModel, CommercialModification>().ReverseMap();
        CreateMap<CommercialModificationHallModel, CommercialModificationHall>().ReverseMap();
        CreateMap<CommercialModificationModel, ApplicationInboxRequest>().ReverseMap();
        CreateMap<CommercialModificationModifiyToggelModel, CommercialModification>().ReverseMap();
        CreateMap<ApplicationRequestResponseModel, CommercialModification>().ReverseMap();
        CreateMap<Commercial, CommercialModification>().ReverseMap();
        CreateMap<FlatCommercialDraft, CommercialModification>().ReverseMap();

        #endregion

        #region Consumptive Modification
        CreateMap<ConsumptiveModificationModel, ConsumptiveModification>().ReverseMap();
        CreateMap<ConsumptiveModificationConcatedModel, ConsumptiveModification>().ReverseMap();
        CreateMap<ConsumptiveModificationCreateModel, ConsumptiveModification>().ReverseMap();
        CreateMap<ConsumptiveModificationPlaceModel, ConsumptiveModification>().ReverseMap();
        CreateMap<ExhibitionDeclarationModel, ConsumptiveModification>().ReverseMap();
        CreateMap<ExhibitionReasonModificationModel, ConsumptiveModification>().ReverseMap();
        CreateMap<FlatConsumptiveDraft, ConsumptiveModificationModel>().ReverseMap();
        CreateMap<ConsumptiveDateModel, ConsumptiveModification>().ReverseMap();
        CreateMap<ConsumptiveModificationHallModel, ConsumptiveModificationHall>().ReverseMap();
        CreateMap<ConsumptiveModificationModel, ApplicationInboxRequest>().ReverseMap();
        CreateMap<ConsumptiveModificationModifiyToggelModel, ConsumptiveModification>().ReverseMap();
        CreateMap<ApplicationRequestResponseModel, ConsumptiveModification>().ReverseMap();
        CreateMap<Consumptive, ConsumptiveModification>().ReverseMap();
        CreateMap<FlatConsumptiveDraft, ConsumptiveModification>().ReverseMap();
        CreateMap<ConsumptiveModificationDatesModel, ConsumptiveModificationDates>().ReverseMap();
        CreateMap<ConsumptiveDatesModel, ConsumptiveModificationDates>().ReverseMap();
        CreateMap<ConsumptiveDates, ConsumptiveModificationDatesModel>().ReverseMap();
        CreateMap<ConsumptiveDates, ConsumptiveModificationDates>().ReverseMap();

        #endregion
        #endregion

        #region NoteTemplate

        CreateMap<NoteTemplate, NoteTemplateModel>().ReverseMap();
        CreateMap<ReplyMessage, ReplyMessageModel>().ReverseMap();

        CreateMap<RelatedRequestsModel, ApplicationInboxRequest>().ReverseMap();
        CreateMap<ServiceAttachment, ServiceAttachmentModel>()
            .ForMember(d => d.Urls, o => o.MapFrom(s => new List<string> { s.AttachmentUrl }));

        #endregion

        #region CancellationBaseRequest
        // ---------------------------
        // 1) CancellationRequest -> CancellationReadModel (reason/attachment + request number)
        // ---------------------------
        //CreateMap<CancellationRequest, CancellationReadModel>()
        //    .ForMember(d => d.RequestNumber, o => o.MapFrom(s => s.RequestNumber))
        //    .ForMember(d => d.CancellationReason, o => o.MapFrom(s => s.CancellationReason))
        //    .ForMember(d => d.AttachementUrl, o => o.MapFrom(s => s.AttachementUrl))
        //    .ForMember(d => d.RequestType, o => o.MapFrom(s => s.RequestType))
        //    .ForMember(d => d.SentDate, o => o.MapFrom(s => s.SentDate))
        //    .ForMember(d => d.Status, o => o.MapFrom(s => s.Status))
        //    .ForMember(d => d.ApplicantName, o => o.MapFrom(s => s.ApplicantName))
        //    .ForMember(d => d.AssigneeName, o => o.MapFrom(s => s.AssigneeName))
        //    // modal fields
        //    .ForMember(d => d.ApplicantNameAr, o => o.MapFrom(s => s.ApplicantNameAr))
        //    .ForMember(d => d.ApplicantBirthDate, o => o.MapFrom(s => s.ApplicantBirthDate))
        //    .ForMember(d => d.ApplicantNationality, o => o.MapFrom(s => s.ApplicantNationality))
        //    .ForMember(d => d.ApplicantNationalityAr, o => o.MapFrom(s => s.ApplicantNationalityAr))
        //    .ForMember(d => d.EmployeeName, o => o.MapFrom(s => s.EmployeeName))
        //    .ForMember(d => d.EmployeeNameAr, o => o.MapFrom(s => s.EmployeeNameAr))
        //    .ForMember(d => d.ApplicantSSN, o => o.MapFrom(s => s.ApplicantSSN))
        //    .ForMember(d => d.LicenceNumber, o => o.MapFrom(s => s.LicenceNumber))
        //    .ForMember(d => d.ApplicantEmail, o => o.MapFrom(s => s.ApplicantEmail))
        //    .ForMember(d => d.ApplicantGender, o => o.MapFrom(s => s.ApplicantGender))
        //    .ForMember(d => d.ApplicantGenderAr, o => o.MapFrom(s => s.ApplicantGenderAr))
        //    .ForMember(d => d.ApplicantEducationLevel, o => o.MapFrom(s => s.ApplicantEducationLevel))
        //    .ForMember(d => d.ApplicantEducationLevelAr, o => o.MapFrom(s => s.ApplicantEducationLevelAr))
        //    .ForMember(d => d.ApplicantPhoneNumber, o => o.MapFrom(s => s.ApplicantPhoneNumber))
        //    .ForMember(d => d.CityName, o => o.MapFrom(s => s.CityName))
        //    .ForMember(d => d.CityNameAr, o => o.MapFrom(s => s.CityNameAr))
        //    .ForMember(d => d.Region, o => o.MapFrom(s => s.Region))
        //    .ForMember(d => d.RegionAr, o => o.MapFrom(s => s.RegionAr));

        // ---------------------------
        // 2) BASE ENTITY -> CancellationReadModel (GREEN CARD ONLY)
        // ---------------------------

        // Workshop -> CancellationReadModel
        CreateMap<Workshop, CancellationReadModel>()
            .ForMember(d => d.RequestNumber, o => o.MapFrom(s => s.RequestNumber))
            .ForMember(d => d.SentDate, o => o.MapFrom(s => s.CreationDate))
            .ForMember(d => d.ApplicantName, o => o.MapFrom(s => s.OwnerName))
            .ForMember(d => d.AssigneeName, o => o.MapFrom(s => s.OfficialAssigneeName))
            .ForMember(d => d.RequestType, o => o.MapFrom(s => s.Service != null ? s.Service.NameAr : null))
            .ForMember(d => d.Status, o => o.Ignore()) // fill from inbox/workflow if you have it
                                                       // don't overwrite cancellation fields
            .ForMember(d => d.CancellationReason, o => o.Ignore())
            .ForMember(d => d.AttachementUrl, o => o.Ignore());

        // MeetingRequest -> CancellationReadModel
        CreateMap<MeetingRequest, CancellationReadModel>()
            .ForMember(d => d.RequestNumber, o => o.MapFrom(s => s.RequestNumber))
            .ForMember(d => d.SentDate, o => o.MapFrom(s => s.CreationDate))
            .ForMember(d => d.ApplicantName, o => o.MapFrom(s => s.OwnerName))
            .ForMember(d => d.AssigneeName, o => o.MapFrom(s => s.OfficialAssigneeName))
            .ForMember(d => d.RequestType, o => o.MapFrom(s => s.Service != null ? s.Service.NameAr : null))
            .ForMember(d => d.Status, o => o.Ignore())
            .ForMember(d => d.CancellationReason, o => o.Ignore())
            .ForMember(d => d.AttachementUrl, o => o.Ignore());

        // Informative -> CancellationReadModel
        CreateMap<Informative, CancellationReadModel>()
            .ForMember(d => d.RequestNumber, o => o.MapFrom(s => s.RequestNumber))
            .ForMember(d => d.SentDate, o => o.MapFrom(s => s.CreationDate))
            .ForMember(d => d.RequestType, o => o.MapFrom(s => s.Service != null ? s.Service.NameAr : null))
            // Informative (from snippet) doesn't include owner/assignee like meetings
            .ForMember(d => d.ApplicantName, o => o.Ignore())
            .ForMember(d => d.AssigneeName, o => o.Ignore())
            .ForMember(d => d.Status, o => o.Ignore())
            .ForMember(d => d.CancellationReason, o => o.Ignore())
            .ForMember(d => d.AttachementUrl, o => o.Ignore());

        // ---------------------------
        // 3) BASE ENTITY -> CancellationBaseRequest (FULL DETAILS)
        // ---------------------------

        // Workshop -> CancellationBaseRequest (convention mapping)
        CreateMap<Workshop, CancellationBaseRequest>();
        CreateMap<MeetingRequest, CancellationBaseRequest>();
        CreateMap<Informative, CancellationBaseRequest>();

        CreateMap<CapabilitiesHeadquarter, CancellationLocationReadModel>()
            .ForMember(d => d.Name, o => o.MapFrom(s => s.NameEn))
            .ForMember(d => d.NameAr, o => o.MapFrom(s => s.NameAr))
            .ReverseMap();

        #endregion

        #region Gathering
        CreateMap<CreateGatheringModel, Gathering>().ReverseMap();
        CreateMap<GatheringRequirementsCompletionModel, Gathering>().ReverseMap();
        CreateMap<GatheringRequestModificationDateModel, Gathering>().ReverseMap();

        CreateMap<MeetingHostPlaceModel, Gathering>()
            .ForMember(
                x => x.Halls,
                cfg => cfg.MapFrom(x => x.HallIds.Select(hall => new GatheringHall() { FKHallId = hall.FkHallId }))
            )
            .ReverseMap()
            .ForMember(
                x => x.HallIds,
                cfg =>
                    cfg.MapFrom(x =>
                        x.Halls.Any()
                            ? x.Halls.Select(hall => new MeetingWriteHallModel() { FkHallId = hall.FKHallId }).ToList()
                            : new()
                    )
            );

        CreateMap<MeetingRequestCategoryAndAddressModel, Gathering>()
            .ForMember(
                x => x.GatheringMediaCoverageLevels,
                cfg =>
                    cfg.MapFrom(x =>
                        x.MeetingMediaCoverageLevels.Select(media => new GatheringMediaCoverageLevel()
                        {
                            FkMediaCoverageLevelId = media.FkMediaCoverageLevel,
                        })
                    )
            )
            .ReverseMap()
            .ForMember(
                x => x.MeetingMediaCoverageLevels,
                cfg =>
                    cfg.MapFrom(x =>
                        x.GatheringMediaCoverageLevels.Any()
                            ? x
                                .GatheringMediaCoverageLevels.Select(x => new MeetingMediaCoverageLevelModel()
                                {
                                    FkMediaCoverageLevel = x.FkMediaCoverageLevelId,
                                })
                                .ToList()
                            : new()
                    )
            );
        CreateMap<MeetingRequestModificationDateModel, Gathering>().ReverseMap();
        CreateMap<MeetingRequestModificationPlaceModel, Gathering>().ReverseMap();
        CreateMap<MeetingHostPlaceReadModel, Gathering>().ReverseMap();
        CreateMap<MeetingHostPlaceReadModel, Gathering>().ReverseMap();
        CreateMap<MeetingRequestModificationDateModel, ApplicationInboxRequest>().ReverseMap();
        CreateMap<SubLookupModel, SubLookup>().ReverseMap();
        CreateMap<SubLookupModel, Gathering>().ReverseMap();
        CreateMap<LookupModel, LookUp>().ReverseMap();
        CreateMap<CreateGatheringModel, Gathering>().ReverseMap();
        CreateMap<LookupModel, Gathering>();
        CreateMap<WriteCapabilitiesHeadquarterModel, Gathering>();

        CreateMap<MeetingRequestApprovalModel, Gathering>().ReverseMap();

        CreateMap<MeetingRequestDataModel, Gathering>().ReverseMap();
        CreateMap<MeetingRequestOwnerDataModel, Gathering>().ReverseMap();
        CreateMap<MeetingRequestApprovalModel, Gathering>().ReverseMap();
        CreateMap<GatheringDetailsReadModel, Gathering>().ReverseMap();
        CreateMap<Gathering, GatheringReadModel>()
            .ForMember(x => x.MeetingRequestDetails, cfg => cfg.MapFrom(src => src))
            .ReverseMap();
        CreateMap<Gathering, MeetingHostPlaceReadModel>().ReverseMap();
        CreateMap<Gathering, MeetingRequestDataReadModel>().ReverseMap();
        CreateMap<Gathering, MeetingRequestOwnerDataReadModel>().ReverseMap();
        CreateMap<Gathering, MeetingRequestApprovalReadModel>().ReverseMap();
        CreateMap<Gathering, MeetingRequestCategoryAndAddressReadModel>().ReverseMap();
        CreateMap<MigrateMettingModel, Gathering>().ReverseMap();

        #endregion

        #region GatheringModification

        CreateMap<GatheringModificationRequirementsCompletionModel, GatheringModification>()
            .ReverseMap()
            .ForMember(x => x.FkParentId, cfg => cfg.MapFrom(src => src.FkGatheringId))
            .ForMember(x => x.MeetingRequestModificationPlaceModel, cfg => cfg.MapFrom(src => src))
            .ForMember(x => x.MeetingRequestApprovalModel, cfg => cfg.MapFrom(src => src))
            .ForMember(x => x.MeetingRequestModificationReasonModel, cfg => cfg.MapFrom(src => src))
            .ForMember(x => x.MeetingRequestModificationDateModel, cfg => cfg.MapFrom(src => src))
            .ForMember(x => x.MeetingModifyToggle, cfg => cfg.MapFrom(src => src))
            .ForMember(x => x.MeetingRequestDetails, cfg => cfg.MapFrom(src => src));

        CreateMap<GatheringModification, GatheringRequestModificationDateModel>().ReverseMap();
        CreateMap<GatheringRequestModificationDateModel, GatheringModification>().ReverseMap();
        CreateMap<GatheringModificationDetailsReadModel, GatheringModification>().ReverseMap();
        CreateMap<MeetingModifyToggle, GatheringModification>().ReverseMap();
        CreateMap<MeetingRequestApprovalModel, GatheringModification>().ReverseMap();

        CreateMap<MeetingRequestModificationGeneralDataModel, GatheringModification>()
            .ForMember(d => d.FkGatheringId, o => o.MapFrom(s => s.FKParentId))
            .ReverseMap();
        CreateMap<MeetingRequestModificationDateModel, GatheringModification>().ReverseMap();
        CreateMap<MeetingRequestModificationPlaceModel, GatheringModification>()
            .ForMember(
                x => x.GatheringModificationHalls,
                cfg =>
                    cfg.MapFrom(x =>
                        x.HallIds.Select(hall => new GatheringModificationHall() { FKHallId = hall.FkHallId })
                    )
            )
            .ReverseMap()
            .ForMember(
                x => x.HallIds,
                cfg =>
                    cfg.MapFrom(src =>
                        src.GatheringModificationHalls.Select(hall => new MeetingWriteHallModel()
                        {
                            FkHallId = hall.FKHallId,
                        })
                    )
            );
        CreateMap<MeetingRequestModificationReasonModel, GatheringModification>().ReverseMap();
        CreateMap<MeetingRequestApprovalModel, GatheringModification>().ReverseMap();
        CreateMap<GatheringModification, UpdateGatheringModificationRequest>().ReverseMap();
        CreateMap<UpdateGatheringModificationRequest, ApplicationInboxRequest>()
            .ForMember(d => d.Id, o => o.Ignore());
        CreateMap<GatheringModification, ApplicationRequestResponseModel>().ReverseMap();
        #endregion

        #region Payments
        CreateMap<WriteServicePriceModel, ServicePrice>();
        CreateMap<ServicePrice, ReadServicePriceModel>();
        #endregion

        #region ProfileData
        #region CapabilitiesHeadquarter Mapping

        CreateMap<CapabilitiesHeadquarter, CapabilitiesHeadquarterMainData>()
            .ForMember(d => d.CapabilitiesHeadquarterUnionNumber, o => o.MapFrom(s => s.UnionNumber))
            .ForMember(d => d.CapabilitiesHeadquarterNameAr, o => o.MapFrom(s => s.NameAr))
            .ForMember(d => d.CapabilitiesHeadquarterNameEn, o => o.MapFrom(s => s.NameEn))
            .ForMember(
                d => d.CapabilitiesHeadquarterCommercialActivityType,
                o => o.MapFrom(s => s.CommercialActivityType)
            )
            .ForMember(
                d => d.CapabilitiesHeadquarterSourceOfCommercialLicense,
                o => o.MapFrom(s => s.SourceOfCommercialLicense)
            )
            .ForMember(d => d.CapabilitiesHeadquarterCEONameAr, o => o.MapFrom(s => s.CEONameAr))
            .ForMember(d => d.CapabilitiesHeadquarterCEONameEn, o => o.MapFrom(s => s.CEONameEn))
            .ForMember(d => d.CapabilitiesHeadquarterSSN, o => o.MapFrom(s => s.SSN))
            .ForMember(d => d.CapabilitiesHeadquarterIssueDate, o => o.MapFrom(s => s.IssueDate))
            .ForMember(d => d.CapabilitiesHeadquarterDueDate, o => o.MapFrom(s => s.DueDate))
            .ForMember(d => d.CapabilitiesHeadquarterPromotionalName, o => o.MapFrom(s => s.PromotionalName))
            .ForMember(d => d.CapabilitiesHeadquarterTotalArea, o => o.MapFrom(s => s.TotalArea))
            .ForMember(d => d.CapabilitiesHeadquarterTotalReceptionArea, o => o.MapFrom(s => s.TotalReceptionArea))
            .ForMember(d => d.CapabilitiesHeadquarterNumberParkingSpaces, o => o.MapFrom(s => s.NumberParkingSpaces))
            .ForMember(d => d.CapabilitiesHeadquarterBioAr, o => o.MapFrom(s => s.BioAr))
            .ForMember(d => d.CapabilitiesHeadquarterBioEn, o => o.MapFrom(s => s.BioEn))
            .ForMember(d => d.CapabilitiesHeadquarterMarketingDocId, o => o.MapFrom(s => s.MarketingDocId))
            .ForMember(
                d => d.CapabilitiesHeadquarterOwnershipCertificateDocId,
                o => o.MapFrom(s => s.OwnershipCertificateDocId)
            )
            .ForMember(
                d => d.CapabilitiesHeadquarterMyCountryLicenseNumber,
                o => o.MapFrom(s => s.MyCountryLicenseNumber)
            )
            .ForMember(
                d => d.CapabilitiesHeadquarterMyCountryLicenseDocId,
                o => o.MapFrom(s => s.MyCountryLicenseDocId)
            )
            .ForMember(d => d.CapabilitiesHeadquarterSafetyLicenseNumber, o => o.MapFrom(s => s.SafetyLicenseNumber))
            .ForMember(d => d.CapabilitiesHeadquarterSafetyLicenseDocId, o => o.MapFrom(s => s.SafetyLicenseDocId))
            .ForMember(d => d.CapabilitiesHeadquarterTouristLicenseNumber, o => o.MapFrom(s => s.TouristLicenseNumber))
            .ForMember(d => d.CapabilitiesHeadquarterTouristLicenseDocId, o => o.MapFrom(s => s.TouristLicenseDocId))
            .ForMember(d => d.CapabilitiesHeadquarterTourismDueDate, o => o.MapFrom(s => s.TourismDueDate))
            .ForMember(d => d.CapabilitiesHeadquarterTotalRantedArea, o => o.MapFrom(s => s.TotalRantedArea))
            .ForMember(d => d.CapabilitiesHeadquarterRoomsCount, o => o.MapFrom(s => s.RoomsCount))
            .ForMember(d => d.CapabilitiesHeadquarterStarsCount, o => o.MapFrom(s => s.StarsCount))
            .ForMember(d => d.CapabilitiesHeadquarterEmail, o => o.MapFrom(s => s.Email))
            .ForMember(d => d.CapabilitiesHeadquarterPhone, o => o.MapFrom(s => s.Phone))
            .ForMember(d => d.CapabilitiesHeadquarterWebsiteUrl, o => o.MapFrom(s => s.WebsiteUrl))
            .ForMember(
                d => d.capabilitiesHeadquarterAccountOwnershipName,
                o => o.MapFrom(s => s.Ownership != null ? s.Ownership.Name : null)
            )
            .ForMember(
                d => d.capabilitiesHeadquarterAccountOwnershipNameAr,
                o => o.MapFrom(s => s.Ownership != null ? s.Ownership.NameAr : null)
            )
            .ForMember(d => d.CapabilitiesHeadquarterTypeName, o => o.MapFrom(s => s.Type != null ? s.Type.Name : null))
            .ForMember(
                d => d.CapabilitiesHeadquarterTypeNameAr,
                o => o.MapFrom(s => s.Type != null ? s.Type.NameAr : null)
            )
            .ForMember(
                d => d.CapabilitiesHeadquarterCategoryName,
                o => o.MapFrom(s => s.Category != null ? s.Category.Name : null)
            )
            .ForMember(
                d => d.CapabilitiesHeadquarterCategoryNameAr,
                o => o.MapFrom(s => s.Category != null ? s.Category.NameAr : null)
            )
            .ForMember(
                d => d.CapabilitiesHeadquarterSubCategoryName,
                o => o.MapFrom(s => s.SubCategory != null ? s.SubCategory.NameEn : null)
            )
            .ForMember(
                d => d.CapabilitiesHeadquarterSubCategoryNameAr,
                o => o.MapFrom(s => s.SubCategory != null ? s.SubCategory.NameAr : null)
            )
            .ForMember(
                d => d.CapabilitiesHeadquarterRulesAndConditionsAcceptance,
                o => o.MapFrom(s => s.RulesAndConditionsAcceptance)
            )
            .ForMember(d => d.Halls, o => o.MapFrom(s => s.Halls))
            // Halls carry no sub-category of their own; expose the venue-level one on each row.
            .AfterMap(
                (s, d) =>
                {
                    if (d.Halls == null || s.SubCategory == null)
                        return;
                    foreach (var hall in d.Halls)
                    {
                        hall.SubCategoryNameEn ??= s.SubCategory.NameEn;
                        hall.SubCategoryNameAr ??= s.SubCategory.NameAr;
                    }
                }
            );

        CreateMap<Hall, CapabilitiesHeadquarterHallData>();
        //CreateMap<HallFeature, CapabilitiesHeadquarterHallFeatureData>();
        CreateMap<HallGallery, CapabilitiesHeadquarterHallGalleryData>();
        //CreateMap<HallService, CapabilitiesHeadquarterHallServiceData>();

        #endregion


        #region Speaker Mapping

        CreateMap<Speaker, SpeakerMainData>()
            .ForMember(d => d.SpeakerFullNameAr, o => o.MapFrom(s => s.FullNameAr))
            .ForMember(d => d.SpeakerFullNameEn, o => o.MapFrom(s => s.FullNameEn))
            .ForMember(d => d.SpeakerEmail, o => o.MapFrom(s => s.Email))
            .ForMember(d => d.SpeakerPhone, o => o.MapFrom(s => s.Phone))
            .ForMember(d => d.SpeakerBio, o => o.MapFrom(s => s.Bio))
            .ForMember(d => d.SpeakerSSN, o => o.MapFrom(s => s.SSN))
            .ForMember(d => d.SpeakerBirthDate, o => o.MapFrom(s => s.BirthDate))
            .ForMember(d => d.SpeakerFkNationalityId, o => o.MapFrom(s => s.FkNationalityId))
            .ForMember(d => d.SpeakerFkGenderId, o => o.MapFrom(s => s.FkGenderId))
            .ForMember(d => d.SpeakerGenderNameAr, o => o.MapFrom(s => s.Gender.LookupAr))
            .ForMember(d => d.SpeakerGenderName, o => o.MapFrom(s => s.Gender.LookupEn))
            .ForMember(d => d.SpeakerCityAr, o => o.MapFrom(s => s.City.LookupAr))
            .ForMember(d => d.SpeakerCity, o => o.MapFrom(s => s.City.LookupEn))
            .ForMember(d => d.speakerRegionAr, o => o.MapFrom(s => s.Region.LookupAr))
            .ForMember(d => d.speakerRegion, o => o.MapFrom(s => s.Region.LookupEn))
            .ForMember(d => d.SpeakerNationality, o => o.MapFrom(s => s.Nationality.LookupEn))
            .ForMember(d => d.SpeakerNationalityAr, o => o.MapFrom(s => s.Nationality.LookupAr))
            .ForMember(d => d.SpeakerSpeciality, o => o.MapFrom(s => s.Speciality))
            .ForMember(d => d.SpeakerFkEducationLevelId, o => o.MapFrom(s => s.FkEducationLevelId))
            .ForMember(d => d.SpeakerEducationLevelAr, o => o.MapFrom(s => s.EducationLevel.LookupAr))
            .ForMember(d => d.SpeakerEducationLevel, o => o.MapFrom(s => s.EducationLevel.LookupEn))
            .ForMember(d => d.SpeakerIsEmailVerified, o => o.MapFrom(s => s.IsEmailVerified))
            .ForMember(d => d.SpeakerFkCityId, o => o.MapFrom(s => s.FkCityId))
            .ForMember(d => d.SpeakerFkRegionId, o => o.MapFrom(s => s.FkRegionId))
            .ForMember(d => d.SpeakerFkResidenceCountryId, o => o.MapFrom(s => s.FkResidenceCountryId))
            .ForMember(d => d.speakerCountryOfResidenceAr, o => o.MapFrom(s => s.ResidenceCountry.LookupAr))
            .ForMember(d => d.speakerCountryOfResidence, o => o.MapFrom(s => s.ResidenceCountry.LookupEn))
            .ForMember(d => d.SpeakerCountryCode, o => o.MapFrom(s => s.CountryCode))
            .ForMember(d => d.SpeakerPersonalPhotoId, o => o.MapFrom(s => s.PersonalPhotoId))
            .ForMember(d => d.SpeakerLicenseDocId, o => o.MapFrom(s => s.LicenseDocId))
            .ForMember(d => d.SpeakerHasOldActivitiesAsSpeaker, o => o.MapFrom(s => s.HasOldActivitiesAsSpeaker))
            .ForMember(d => d.SpeakerRulesAndTermsAcceptance, o => o.MapFrom(s => s.RulesAndTermsAcceptance));

        #endregion


        CreateMap<SpeakerEvent, SpeakerPastEventData>()
            .ForMember(d => d.EconomicSectionAr, o => o.MapFrom(s => s.EconomicSection.NameAr))
            .ForMember(d => d.EconomicSectionEn, o => o.MapFrom(s => s.EconomicSection.NameEn))
            .ForMember(d => d.ClassificationGroupAr, o => o.MapFrom(s => s.ClassificationGroup.NameAr))
            .ForMember(d => d.ClassificationGroupEn, o => o.MapFrom(s => s.ClassificationGroup.Name))
            .ForMember(d => d.CategoryAr, o => o.MapFrom(s => s.Category.NameAr))
            .ForMember(d => d.CategoryEn, o => o.MapFrom(s => s.Category.NameEn))
            .ForMember(d => d.CountryAr, o => o.MapFrom(s => s.Country.LookupAr))
            .ForMember(d => d.CountryEn, o => o.MapFrom(s => s.Country.LookupEn))
            .ForMember(d => d.ServiceAr, o => o.MapFrom(s => s.Service.NameAr))
            .ForMember(d => d.ServiceEn, o => o.MapFrom(s => s.Service.Name));

        #region Company Mapping

        CreateMap<Company, CompanyMainData>()
            .ForMember(d => d.CompanyUnionNumber, o => o.MapFrom(s => s.UnionNumber))
            .ForMember(d => d.CompanyActivityCommercialType, o => o.MapFrom(s => s.ActivityCommercialType))
            .ForMember(d => d.CompanyActivityCommercialTypeAr, o => o.MapFrom(s => s.ActivityCommercialTypeAr))
            .ForMember(d => d.CompanySourceCommercialName, o => o.MapFrom(s => s.SourceCommercialName))
            .ForMember(d => d.CompanyNameAr, o => o.MapFrom(s => s.NameAr))
            .ForMember(d => d.CompanyName, o => o.MapFrom(s => s.Name))
            .ForMember(d => d.CompanyLicanceStatus, o => o.MapFrom(s => s.LicanceStatus))
            .ForMember(d => d.CompanyLicanceStatusAr, o => o.MapFrom(s => s.LicanceStatusAr))
            .ForMember(d => d.CompanyStartLicanceDate, o => o.MapFrom(s => s.StartLicanceDate))
            .ForMember(d => d.CompanyAnnualConfirmationDate, o => o.MapFrom(s => s.AnnualConfirmationDate))
            .ForMember(d => d.CompanyPhoneNumber, o => o.MapFrom(s => s.PhoneNumber))
            .ForMember(d => d.CompanyCompanyType, o => o.MapFrom(s => s.CompanyType))
            .ForMember(d => d.CompanyCompanyTypeAr, o => o.MapFrom(s => s.CompanyTypeAr))
            .ForMember(d => d.CompanyOwnerName, o => o.MapFrom(s => s.OwnerName))
            .ForMember(d => d.CompanySSN, o => o.MapFrom(s => s.SSN))
            .ForMember(d => d.CompanyPublicName, o => o.MapFrom(s => s.PublicName))
            .ForMember(d => d.CompanyLicanceCountryNumber, o => o.MapFrom(s => s.LicanceCountryNumber))
            .ForMember(d => d.CompanyWebsiteUrl, o => o.MapFrom(s => s.WebsiteUrl))
            .ForMember(d => d.CompanyEmail, o => o.MapFrom(s => s.Email))
            //.ForMember(d => d.CompanyIsEmailVerified, o => o.MapFrom(s => s.IsEmailVerified))
            .ForMember(d => d.CompanyRulesAcceptance, o => o.MapFrom(s => s.RulesAcceptance));

        CreateMap<ProfessionalScientificHealthAssociation, ProfessionalScientificHealthAssociationMainData>()
            .ForMember(d => d.ProfessionalScientificHealthAssociationUnionNumber, o => o.MapFrom(s => s.UnionNumber))
            .ForMember(
                d => d.ProfessionalScientificHealthAssociationActivityCommercialType,
                o => o.MapFrom(s => s.CommercialActivityType)
            )
            .ForMember(
                d => d.ProfessionalScientificHealthAssociationActivityCommercialTypeAr,
                o => o.MapFrom(s => s.CommercialActivityType)
            )
            .ForMember(d => d.ProfessionalScientificHealthAssociationName, o => o.MapFrom(s => s.AssociationName))
            .ForMember(d => d.ProfessionalScientificHealthAssociationNameAr, o => o.MapFrom(s => s.AssociationName))
            .ForMember(
                d => d.ProfessionalScientificHealthAssociationSourceCommercialName,
                o => o.MapFrom(s => s.SourceOfCommercialLicense)
            )
            .ForMember(
                d => d.ProfessionalScientificHealthAssociationStartLicanceDate,
                o => o.MapFrom(s => s.RegistryStartDate)
            )
            .ForMember(
                d => d.ProfessionalScientificHealthAssociationAnnualConfirmationDate,
                o => o.MapFrom(s => s.RegistryEndDate)
            )
            .ForMember(d => d.ProfessionalScientificHealthAssociationPhoneNumber, o => o.MapFrom(s => s.Phone))
            .ForMember(d => d.ProfessionalScientificHealthAssociationType, o => o.MapFrom(s => s.AssociationType))
            .ForMember(d => d.ProfessionalScientificHealthAssociationeTypeAr, o => o.MapFrom(s => s.AssociationType))
            .ForMember(
                d => d.ProfessionalScientificHealthAssociationOwnerName,
                o => o.MapFrom(s => s.OwnerOrExecutiveManagerName)
            )
            .ForMember(d => d.ProfessionalScientificHealthAssociationSSN, o => o.MapFrom(s => s.IdentityNumber))
            .ForMember(d => d.ProfessionalScientificHealthAssociationPublicName, o => o.MapFrom(s => s.PromotionalName))
            .ForMember(
                d => d.ProfessionalScientificHealthAssociationLicanceCountryNumber,
                o => o.MapFrom(s => s.BaladyLicenseNumber)
            )
            .ForMember(d => d.ProfessionalScientificHealthAssociationWebsiteUrl, o => o.MapFrom(s => s.WebsiteUrl))
            .ForMember(d => d.ProfessionalScientificHealthAssociationEmail, o => o.MapFrom(s => s.Email))
            //.ForMember(
            //    d => d.ProfessionalScientificHealthAssociationIsEmailVerified,
            //    o => o.MapFrom(s => s.IsEmailVerified)
            //)
            .ForMember(
                d => d.ProfessionalScientificHealthAssociationRulesAcceptance,
                o => o.MapFrom(s => s.RulesAndConditionsAcceptance)
            )
            .ForMember(d => d.LicenseNumber, o => o.MapFrom(s => s.LicenseNumber))
            .ForMember(d => d.LicenseAttachmentDocId, o => o.MapFrom(s => s.LicenseAttachmentDocId));
        ;
        CreateMap<CharitableOrganization, CharitableOrganizationMainData>()
            .ForMember(d => d.CharitableOrganizationUnionNumber, o => o.MapFrom(s => s.UnionNumber))
            .ForMember(
                d => d.CharitableOrganizationActivityCommercialType,
                o => o.MapFrom(s => s.CommercialActivityType)
            )
            .ForMember(
                d => d.CharitableOrganizationActivityCommercialTypeAr,
                o => o.MapFrom(s => s.CommercialActivityType)
            )
            .ForMember(d => d.CharitableOrganizationName, o => o.MapFrom(s => s.AssociationName))
            .ForMember(d => d.CharitableOrganizationNameAr, o => o.MapFrom(s => s.AssociationName))
            .ForMember(
                d => d.CharitableOrganizationSourceCommercialName,
                o => o.MapFrom(s => s.SourceOfCommercialLicense)
            )
            .ForMember(d => d.CharitableOrganizationStartLicanceDate, o => o.MapFrom(s => s.RegistryStartDate))
            .ForMember(d => d.CharitableOrganizationAnnualConfirmationDate, o => o.MapFrom(s => s.RegistryEndDate))
            .ForMember(d => d.CharitableOrganizationPhoneNumber, o => o.MapFrom(s => s.Phone))
            .ForMember(d => d.CharitableOrganizationType, o => o.MapFrom(s => s.AssociationType))
            .ForMember(d => d.CharitableOrganizationTypeAr, o => o.MapFrom(s => s.AssociationType))
            .ForMember(d => d.CharitableOrganizationOwnerName, o => o.MapFrom(s => s.OwnerOrExecutiveManagerName))
            .ForMember(d => d.CharitableOrganizationSSN, o => o.MapFrom(s => s.IdentityNumber))
            .ForMember(d => d.CharitableOrganizationPublicName, o => o.MapFrom(s => s.PromotionalName))
            .ForMember(d => d.CharitableOrganizationLicanceCountryNumber, o => o.MapFrom(s => s.BaladyLicenseNumber))
            .ForMember(d => d.CharitableOrganizationWebsiteUrl, o => o.MapFrom(s => s.WebsiteUrl))
            .ForMember(d => d.CharitableOrganizationEmail, o => o.MapFrom(s => s.Email))
            //.ForMember(
            //    d => d.ProfessionalScientificHealthAssociationIsEmailVerified,
            //    o => o.MapFrom(s => s.IsEmailVerified)
            //)
            .ForMember(
                d => d.CharitableOrganizationRulesAcceptance,
                o => o.MapFrom(s => s.RulesAndConditionsAcceptance)
            )
            .ForMember(d => d.LicenseNumber, o => o.MapFrom(s => s.LicenseNumber))
            .ForMember(d => d.LicenseAttachmentDocId, o => o.MapFrom(s => s.LicenseAttachmentDocId));
        ;

        CreateMap<LinkedAccount, ProfileData>()
            .ForMember(d => d.EntityTypeId, o => o.MapFrom(s => s.EntityTypeId))
            .ForMember(d => d.HeaderData, o => o.MapFrom(s => s))
            .ForMember(dest => dest.HeaderData, opt => opt.MapFrom(src => src));

        CreateMap<LinkedAccount, HeaderData>()
            .ForMember(d => d.StatusName, o => o.MapFrom(s => s.Status.Name))
            .ForMember(d => d.StatusNameAr, o => o.MapFrom(s => s.Status.NameAr))
            .ForMember(d => d.AccountManagerName, o => o.MapFrom(s => s.Name))
            .ForMember(d => d.AccountManagerNameAr, o => o.MapFrom(s => s.NameAr))
            .ForMember(d => d.PhoneNumber, o => o.MapFrom(s => s.PhoneNumber))
            .ForMember(d => d.Email, o => o.MapFrom(s => s.Email))
            .ForMember(d => d.WebsiteUrl, o => o.MapFrom(s => s.Company != null ? s.Company.WebsiteUrl : null));

        CreateMap<Company, AddressData>()
            .ForMember(d => d.BuildingNumber, o => o.MapFrom(s => s.BuildingNumber))
            .ForMember(d => d.Street, o => o.MapFrom(s => s.Street))
            .ForMember(d => d.RegionName, o => o.MapFrom(s => s.RegionName))
            .ForMember(d => d.RegionNameAr, o => o.MapFrom(s => s.RegionNameAr))
            .ForMember(d => d.City, o => o.MapFrom(s => s.City))
            .ForMember(d => d.CityAr, o => o.MapFrom(s => s.CityAr))
            .ForMember(d => d.PostNumber, o => o.MapFrom(s => s.PostNumber));

        CreateMap<CapabilitiesHeadquarter, AddressData>()
            .ForMember(d => d.BuildingNumber, o => o.MapFrom(s => s.BuildingNumber))
            .ForMember(d => d.Street, o => o.MapFrom(s => s.Street))
            .ForMember(d => d.RegionName, o => o.MapFrom(s => s.Destrict))
            .ForMember(d => d.RegionNameAr, o => o.MapFrom(s => s.Destrict))
            .ForMember(d => d.City, o => o.MapFrom(s => s.City != null ? s.City.SubLookupEn : null))
            .ForMember(d => d.CityAr, o => o.MapFrom(s => s.City != null ? s.City.SubLookupAr : null))
            .ForMember(d => d.PostNumber, o => o.MapFrom(s => s.PostalCode));

        #endregion
        CreateMap<Governmental, AddressData>()
            .ForMember(d => d.BuildingNumber, o => o.MapFrom(s => s.BuildingNumber))
            .ForMember(d => d.Street, o => o.MapFrom(s => s.Street))
            .ForMember(d => d.RegionName, o => o.MapFrom(s => s.Destrict))
            .ForMember(d => d.RegionNameAr, o => o.MapFrom(s => s.Destrict))
            .ForMember(d => d.City, o => o.MapFrom(s => s.City != null ? s.City : null))
            .ForMember(d => d.CityAr, o => o.MapFrom(s => s.City != null ? s.City : null));

        CreateMap<ProfessionalScientificHealthAssociation, AddressData>()
            .ForMember(d => d.BuildingNumber, o => o.MapFrom(s => s.BuildingNumber))
            .ForMember(d => d.Street, o => o.MapFrom(s => s.Street))
            .ForMember(d => d.RegionName, o => o.MapFrom(s => s.District))
            .ForMember(d => d.PostNumber, o => o.MapFrom(s => s.PostalCode))
            .ForMember(d => d.RegionNameAr, o => o.MapFrom(s => s.District))
            .ForMember(d => d.City, o => o.MapFrom(s => s.City != null ? s.City : null))
            .ForMember(d => d.CityAr, o => o.MapFrom(s => s.City != null ? s.City : null));

        CreateMap<CharitableOrganization, AddressData>()
            .ForMember(d => d.BuildingNumber, o => o.MapFrom(s => s.BuildingNumber))
            .ForMember(d => d.PostNumber, o => o.MapFrom(s => s.PostalCode))
            .ForMember(d => d.Street, o => o.MapFrom(s => s.Street))
            .ForMember(d => d.RegionName, o => o.MapFrom(s => s.District))
            .ForMember(d => d.RegionNameAr, o => o.MapFrom(s => s.District))
            .ForMember(d => d.City, o => o.MapFrom(s => s.City != null ? s.City : null))
            .ForMember(d => d.CityAr, o => o.MapFrom(s => s.City != null ? s.City : null));

        CreateMap<InvoiceData, Invoice>().ReverseMap();
        CreateMap<Governmental, GovernmentalMainData>().ReverseMap();
        CreateMap<core.Entities.Master.Service, AvailableServiceData>().ReverseMap();

        #endregion


        #region Internship
        CreateMap<MeetingRequestModificationPlaceModel, InternshipModification>()
            .ForMember(
                x => x.InternshipModificationHalls,
                cfg =>
                    cfg.MapFrom(src =>
                        src.HallIds.Select(x => new InternshipModificationHall() { FKHallId = x.FkHallId })
                    )
            );
        CreateMap<Internship, MeetingRequestModificationDateModel>();
        CreateMap<MigrateMettingModel, Internship>().ReverseMap();
        CreateMap<MigrateInternshipModel, Internship>().ReverseMap();

        #endregion

        #region Workshop
        CreateMap<MeetingRequestModificationPlaceModel, WorkshopModification>()
            .ForMember(
                x => x.WorkshopModificationHalls,
                cfg =>
                    cfg.MapFrom(src =>
                        src.HallIds.Select(x => new WorkshopModificationHall() { FKHallId = x.FkHallId })
                    )
            );
        CreateMap<Workshop, MeetingRequestModificationDateModel>();
        CreateMap<MigrateMettingModel, Workshop>().ReverseMap();
        CreateMap<MigrateWorkshopModel, Workshop>();

        #endregion

        #region Lecture
        CreateMap<MeetingRequestModificationPlaceModel, LectureModification>()
            .ForMember(
                x => x.LectureModificationHalls,
                cfg =>
                    cfg.MapFrom(src => src.HallIds.Select(x => new LectureModificationHall() { FKHallId = x.FkHallId }))
            );

        CreateMap<Lecture, MeetingRequestModificationDateModel>();
        CreateMap<MigrateMettingModel, Lecture>().ReverseMap();
        #endregion

        #region Gathering
        CreateMap<MeetingRequestModificationPlaceModel, GatheringModification>()
            .ForMember(
                x => x.GatheringModificationHalls,
                cfg =>
                    cfg.MapFrom(src =>
                        src.HallIds.Select(x => new GatheringModificationHall() { FKHallId = x.FkHallId })
                    )
            );
        CreateMap<Gathering, MeetingRequestModificationDateModel>();

        #endregion
        #region EventReport
        CreateMap<EventReport, MainEventReportModel>().ReverseMap();
        #endregion
    }
}
