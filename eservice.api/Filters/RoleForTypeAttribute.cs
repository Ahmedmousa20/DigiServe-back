using Core.Entities;
using core.Entities.Accounts;
using core.Entities.Accounts.CapabilitiesHeadquarters;
using core.Entities.Accounts.CapabilitiesHeadquarters.Halls;
using core.Entities.Accounts.Comapanies;
using core.Entities.Accounts.Governmentals;
using core.Entities.Accounts.ProfessionalScientificHealthAssociations;
using core.Entities.Accounts.Speakers;
using core.Entities.Accounts.TrainingCenters;
using core.Entities.Auth;
using core.Entities.EconomicClassification;
using core.Entities.NoteTemplate;
using core.Entities.Payments;
using core.Entities.ReplyMessage;
using core.Entities.services;
using core.Entities.Services;
using core.Entities.Services.CancellationRequest;
using core.Entities.Services.Exhibition.Commercials.Modification;
using core.Entities.Services.Exhibition.Commercials.New;
using core.Entities.Services.Exhibition.Consumptives.Modification;
using core.Entities.Services.Exhibition.Consumptives.New;
using core.Entities.Services.Exhibition.Informatives.Modification;
using core.Entities.Services.Exhibition.Informatives.New;
using core.Entities.Services.Meetings.Gatherings.Modification;
using core.Entities.Services.Meetings.Gatherings.New;
using core.Entities.Services.Meetings.Internships.Modification;
using core.Entities.Services.Meetings.Internships.New;
using core.Entities.Services.Meetings.Lecture.Modification;
using core.Entities.Services.Meetings.Lecture.New;
using core.Entities.Services.Meetings.Workshops;
using core.Entities.Services.Meetings.Workshops.Modification;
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
using core.Entities.Setting.Links;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using core.Entities.Accounts.CharitableOrganizations;

namespace api.Filters;

public class RoleForTypeAttribute : Attribute, IAuthorizationFilter
{
    private readonly Dictionary<Type, string[]> _roleMap;

    public RoleForTypeAttribute()
    {
        _roleMap = new Dictionary<Type, string[]>
        {
            #region Auth
            {
                typeof(UserProfile),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(UserAuditing),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(UserSecurity),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(Privilege),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(UserLoginHistory),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(UserOtpHistory),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(InternalUserProfile),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(ApplicationRole),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            #endregion

            #region Lookup
            {
                typeof(Nationality),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(Status),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(Country),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(City),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(Region),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(RoleActionDefault),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(EventType),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(Faq),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(MessageType),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(LookUp),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(LookupType),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(SubLookup),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(EventReport),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            #endregion

            #region Default Actions
            {
                typeof(DefaultAction),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(ProfileDefaultAction),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            #endregion

            #region Settings
            {
                typeof(EnumMain),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(EnumValue),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(SocialMediaLinks),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(MailTemplate),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(MailTemplateParameter),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(Survey),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(SurveyQuestion),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(SurveyResults),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(EntityType),
                new[] { UserRoles.Internal.Admin, UserRoles.External.Applicant, UserRoles.External.Applicant }
            },
            {
                typeof(Otp),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(SystemSetting),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(NonObjection),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            #endregion

            #region Master
            {
                typeof(AboutUs),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(TermsAndConditions),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(PrivacyPolicy),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(ContactUs),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(Rate),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(Subscribe),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(FeedBack),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(FeedBackResult),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(FeedBackQuestionChecked),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(ServiceEntityType),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(SupportService),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            #endregion

            #region Economic Classification
            {
                typeof(EconomicSection),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(ClassificationGroup),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            #endregion

            #region Services Domain
            {
                typeof(ApplicantDraft),
                new[] { UserRoles.Internal.Admin, UserRoles.External.Applicant, UserRoles.External.Applicant }
            },
            {
                typeof(RequestActionLog),
                new[]
                {
                    UserRoles.Internal.EmployeeLicensing,
                    UserRoles.Internal.ReadOnlyUser,
                    UserRoles.Internal.GeneralLicensingDirector,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                }
            },
            {
                typeof(Category),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(EventManager),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(LevelOfMediaCoverage),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(Workshop),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                    UserRoles.Internal.EmployeeLicensing,
                    UserRoles.Internal.ReadOnlyUser,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(Lecture),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                    UserRoles.Internal.EmployeeLicensing,
                    UserRoles.Internal.ReadOnlyUser,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(Internship),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                    UserRoles.Internal.EmployeeLicensing,
                    UserRoles.Internal.ReadOnlyUser,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(InternshipModification),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                    UserRoles.Internal.EmployeeLicensing,
                    UserRoles.Internal.ReadOnlyUser,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(WorkshopHall),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(ApplicationInboxRequest),
                new[]
                {
                    UserRoles.External.Applicant,
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.EmployeeLicensing,
                    UserRoles.Internal.ReadOnlyUser,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(WorkshopModification),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(WorkshopModificationHall),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(LectureModification),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                    UserRoles.Internal.EmployeeLicensing,
                    UserRoles.Internal.ReadOnlyUser,
                }
            },
            {
                typeof(LectureModificationHall),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(CancellationRequest),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.EmployeeLicensing,
                    UserRoles.Internal.ReadOnlyUser,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(VisaAttestationRequest),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.EmployeeLicensing,
                    UserRoles.Internal.ReadOnlyUser,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(NoteTemplate),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.EmployeeLicensing,
                    UserRoles.Internal.ReadOnlyUser,
                }
            },
            {
                typeof(ReplyMessage),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.EmployeeLicensing,
                    UserRoles.Internal.ReadOnlyUser,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(ServiceAttachment),
                new[] { UserRoles.Internal.Admin, UserRoles.External.Applicant, UserRoles.External.Applicant }
            },
            {
                typeof(Gathering),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                    UserRoles.Internal.EmployeeLicensing,
                    UserRoles.Internal.ReadOnlyUser,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(GatheringModification),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                    UserRoles.Internal.EmployeeLicensing,
                    UserRoles.Internal.ReadOnlyUser,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            #endregion
            #region Exhibition

            #region Informative
            {
                typeof(Informative),
                new[] { UserRoles.Internal.Admin, UserRoles.External.Applicant, UserRoles.External.Applicant }
            },
            {
                typeof(InformativeHall),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(ProductServiceType),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(InformativeModification),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            #endregion

            #region commercial

            {
                typeof(Commercial),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.Internal.EmployeeLicensing,
                    UserRoles.Internal.ReadOnlyUser,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(CommercialModification),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            #endregion

            #region conference

            {
                typeof(Conference),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.Internal.EmployeeLicensing,
                    UserRoles.Internal.ReadOnlyUser,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(ConferenceModification),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            #endregion

            #region Consumptive

            {
                typeof(Consumptive),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.Internal.EmployeeLicensing,
                    UserRoles.Internal.ReadOnlyUser,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(ConsumptiveModification),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            #endregion
            #endregion

            #region summit

            #region Accompanying Commercial

            {
                typeof(AccompanyingCommercial),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.Internal.EmployeeLicensing,
                    UserRoles.Internal.ReadOnlyUser,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(AccompanyingCommercialModification),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            #endregion

            #region Accompanying Consumptive

            {
                typeof(AccompanyingConsumptive),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.Internal.EmployeeLicensing,
                    UserRoles.Internal.ReadOnlyUser,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(AccompanyingConsumptiveModification),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            #endregion
            #region Fourm
            {
                typeof(Forum),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.Internal.EmployeeLicensing,
                    UserRoles.Internal.ReadOnlyUser,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(ForumModification),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            #endregion

            #region Seminar

            {
                typeof(Seminar),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.Internal.EmployeeLicensing,
                    UserRoles.Internal.ReadOnlyUser,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(SeminarModification),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            #endregion

            #endregion

            #region Accounts
            {
                typeof(Company),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            { typeof(Speaker), new[] { UserRoles.Internal.Admin, UserRoles.External.Applicant } },
            {
                typeof(LinkedAccount),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.Internal.EmployeeLicensing,
                    UserRoles.Internal.ReadOnlyUser,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(CapabilitiesHeadquarter),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(HallFeature),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(Hall),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(HallService),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(Governmental),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(CharitableOrganization),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(ProfessionalScientificHealthAssociation),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            {
                typeof(TrainingCenter),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            #endregion

            #region Payments
            {
                typeof(Invoice),
                new[]
                {
                    UserRoles.Internal.Admin,
                    UserRoles.External.Applicant,
                    UserRoles.Internal.LicensingManager,
                    UserRoles.Internal.GeneralLicensingDirector,
                }
            },
            { typeof(ServicePrice), new[] { UserRoles.Internal.Admin } },
            #endregion
        };
    }

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        // Get controller type
        var descriptor = context.ActionDescriptor as ControllerActionDescriptor;

        if (descriptor == null)
        {
            context.Result = new ForbidResult();
            return;
        }

        var controllerType = descriptor.ControllerTypeInfo.AsType();

        // Extract TEntity from GenericController<TEntity, ...>
        var entityType = controllerType.BaseType?.GetGenericArguments().FirstOrDefault();

        if (entityType == null || !_roleMap.TryGetValue(entityType, out var allowedRoles))
        {
            context.Result = new ForbidResult();
            return;
        }

        var user = context.HttpContext.User;

        var authorized = allowedRoles.Any(role => user.IsInRole(role));

        if (!authorized)
            context.Result = new ForbidResult();
    }
}
