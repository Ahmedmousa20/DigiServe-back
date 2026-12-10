using eservice.infrastructure.Unit;
using eservice.integration.SaudiMinistryCommerce.Service;
using eservice.integration.SMS.Service;
using infra.Persistence.Interceptors;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters.Halls;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters.HallServices;
using infra.Repository.Modules.Accounts.CharitableOrganizations;
using infra.Repository.Modules.Accounts.Comapanies;
using infra.Repository.Modules.Accounts.ExternalSpeakers;
using infra.Repository.Modules.Accounts.ProfessionalScientificHealthAssociations;
using infra.Repository.Modules.Accounts.Speakers;
using infra.Repository.Modules.Admin.Master;
using infra.Repository.Modules.Audit;
using infra.Repository.Modules.Admin.Master.Service;
using infra.Repository.Modules.Authentication;
using infra.Repository.Modules.Authentication.InternalUserProfile;
using infra.Repository.Modules.Authentication.Role;
using infra.Repository.Modules.Authentication.User;
using infra.Repository.Modules.Authentication.UserAuditing;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.EconomicClassification.Group;
using infra.Repository.Modules.Lookup;
using infra.Repository.Modules.Lookup.Look_Up;
using infra.Repository.Modules.Lookup.Status;
using infra.Repository.Modules.Lookup.SubLookup;
using infra.Repository.Modules.Orders;
using infra.Repository.Modules.Payments;
using infra.Repository.Modules.Payments.AccountPrices;
using infra.Repository.Modules.Payments.ServicePrices;
using infra.Repository.Modules.Services.ApplicantDrafts;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.EventManagers;
using infra.Repository.Modules.Services.EventReports;
using infra.Repository.Modules.Services.Exhbition.Commercials.Modification;
using infra.Repository.Modules.Services.Exhbition.Commercials.New;
using infra.Repository.Modules.Services.Exhbition.Conferences.New;
using infra.Repository.Modules.Services.Exhbition.Consumptives.Modification;
using infra.Repository.Modules.Services.Exhbition.Consumptives.New;
using infra.Repository.Modules.Services.Exhbition.Forums.New;
using infra.Repository.Modules.Services.Exhbition.Informatives.Modification;
using infra.Repository.Modules.Services.Exhbition.Informatives.New;
using infra.Repository.Modules.Services.Meetings.Cancellation;
using infra.Repository.Modules.Services.Meetings.Gatherings.Modification;
using infra.Repository.Modules.Services.Meetings.Gatherings.New;
using infra.Repository.Modules.Services.Meetings.Internships.Modification;
using infra.Repository.Modules.Services.Meetings.Internships.New;
using infra.Repository.Modules.Services.Meetings.Lectures.Modification;
using infra.Repository.Modules.Services.Meetings.Lectures.New;
using infra.Repository.Modules.Services.Meetings.Workshops.Modification;
using infra.Repository.Modules.Services.Meetings.Workshops.New;
using infra.Repository.Modules.Services.ReplyMessages;
using infra.Repository.Modules.Services.RequestActionLogs;
using infra.Repository.Modules.Services.Summits.AccompanyingCommercials.Modification;
using infra.Repository.Modules.Services.Summits.AccompanyingCommercials.New;
using infra.Repository.Modules.Services.Summits.AccompanyingConsumptives.Modification;
using infra.Repository.Modules.Services.Summits.AccompanyingConsumptives.New;
using infra.Repository.Modules.Services.Summits.Conferences.Modification;
using infra.Repository.Modules.Services.Summits.Conferences.New;
using infra.Repository.Modules.Services.Summits.Forums.Modification;
using infra.Repository.Modules.Services.Summits.Forums.New;
using infra.Repository.Modules.Services.Summits.Seminars.Modification;
using infra.Repository.Modules.Services.Summits.Seminars.New;
using infra.Repository.Modules.Services.VisaAttestations;
using infra.Repository.Modules.Setting;
using infra.Repository.Modules.Setting.NonObjection;
using infra.Repository.Modules.Setting.Otps;
using infra.Repository.Modules.Setting.SurveyDetails;
using infra.Repository.Modules.Setting.SystemSettings;
using infra.UserContext;
using Infrastructure.Interfaces;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Service.Admin.Master;
using Services.Admin.Lookup;
using Services.Admin.Master;
using Services.Authentication.AdminAuth;
using services.Common.Audit;
using Services.Email;
using Services.FileUpload;
using Services.JwtSetting;
using services.Modules.Admin.Login;
using services.Modules.Portal.Events;
using services.CronJobs.EmaraReport;
using services.Modules.services.ServicesCalenders.Shared;
using services.Modules.services.Shared.ApplicationRequestShared;
using services.Modules.Setting.EnumValue;

namespace Infrastructure.Configuration;

public static class DependencyInjection
{
    public static IServiceCollection ImplementPersistence(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.TryAddSingleton<IHttpContextAccessor, HttpContextAccessor>();
        services.AddHttpContextAccessor();
        services.AddScoped<infra.Utilities.CookiesPrefix>();
        services.AddScoped<ISaveChangesInterceptor, EServiceChangesInterceptor>();
        services.AddDbContext<ApplicationDBContext>(
            (sp, option) =>
            {
                var interceptor = sp.GetRequiredService<ISaveChangesInterceptor>();
                option
                    // See the note in eservice.api PersistenceIdentityExtensions: migrations
                    // live in eservice.migrations, which is not referenced from the app.
                    .UseSqlServer(
                        configuration.GetConnectionString("myConnection"),
                        sql => sql.MigrationsAssembly("eservice.migrations")
                    )
                    .EnableSensitiveDataLogging()
                    .AddInterceptors(interceptor);
            }
        );
        services.AddScoped(sp => new Lazy<ApplicationDBContext>(() => sp.GetRequiredService<ApplicationDBContext>()));
        //

        services
            .AddSignalR(e =>
            {
                e.MaximumReceiveMessageSize = 102400000;
                e.EnableDetailedErrors = true;
                e.ClientTimeoutInterval = TimeSpan.FromMinutes(1);
            })
            .AddSqlServer(options =>
            {
                options.ConnectionString = configuration.GetConnectionString("myConnection");
                options.TableCount = 3; // Optional: Number of tables to use for partitioning (default is 1)
            });
        services.AddHttpClient();

        services.AddScoped<IUnitOfWork, UnitOfWork.UnitOfWork>();
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IOtpRepository, OtpRepository>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IexternalAuthService, ExternalAuthService>();

        services.AddScoped<IEmailService>(sp =>
        {
            var environment = sp.GetRequiredService<IHostEnvironment>();
            // The 3pillars testing server (IIS site eserv_backend) runs as "Testing". Without it here every
            // handler that sends notifications fails to resolve, so its Quartz jobs die without a trace.
            if (environment.IsDevelopment() || environment.IsStaging() || environment.IsEnvironment("Testing"))
                return ActivatorUtilities.CreateInstance<StagingEmailService>(sp);

            if (environment.IsProduction())
                return ActivatorUtilities.CreateInstance<ProductionEmailService>(sp);

            throw new InvalidOperationException(
                $"Email service is not configured for environment '{environment.EnvironmentName}'."
            );
        });
        services.AddScoped<ISMSService, SMSService>();

        services.AddScoped<INationalityService, NationalityService>();
        services.AddScoped<IRegionService, RegionService>();

        services.AddScoped<IEventTypeService, EventTypeService>();
        services.AddScoped<IMessageTypeService, MessageTypeService>();
        services.AddScoped<ISubscribeService, SubscribeService>();
        services.AddScoped<ISpeakerRepository, SpeakerRepository>();

        #region Master
        services.AddScoped<IUnit, Unit>();
        services.AddScoped<IContactUsService, ContactUsService>();
        services.AddScoped<IFeedBackQuestionCheckedService, FeedBackQuestionCheckedService>();
        services.AddScoped<IRateRepository, RateRepository>();
        services.AddScoped<IFeedBackResultRepository, FeedBackResultRepository>();
        services.AddScoped<IServiceRepository, ServiceRepository>();

        #endregion

        #region Setting
        services.AddScoped<IEnumValueService, EnumValueService>();
        services.AddScoped<IMailTemplateRepositiory, MailTemplateRepositiory>();
        services.AddScoped<ISurveyRepository, SurveyRepository>();
        services.AddScoped<ISystemSettingRepository, SystemSettingRepository>();
        #endregion

        #region Search
        services.AddScoped<ISearchService, SearchService>();

        #endregion

        #region FileUpload
        // Typed client with a long timeout: large files (e.g. 50MB videos sent as base64) take longer
        // than HttpClient's default 100 seconds to forward to the file server.
        services.AddHttpClient<IFileUploadService, FileUploadService>(client =>
            client.Timeout = TimeSpan.FromMinutes(configuration.GetValue("FileConfiguration:TimeoutMinutes", 10))
        );
        #endregion

        #region Portal
        services.AddScoped<IPortalEventService, PortalEventService>();
        #endregion

        #region Emara report
        services.AddScoped<IEmaraReportDataProvider, EmaraReportDataProvider>();
        services.AddScoped<IEmaraReportService, EmaraReportService>();
        #endregion

        #region Login
        services.AddScoped<ILoginUserProfileService, LoginProfileService>();
        services.AddScoped<IPrivilegeService, PrivilegeService>();
        #endregion

        #region Background Services
        //services.AddHostedService<SurveyBackgroundService>();
        #endregion

        #region Status
        services.AddScoped<IStatusRepository, StatusRepository>();
        #endregion

        #region Auth
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IUserProfileRepository, UserProfileRepository>();
        services.AddScoped<IUserAuditingRepository, UserAuditingRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUserContext, UserContext>();
        services.AddScoped<IUserSecurityRepository, UserSecurityRepository>();
        services.AddScoped<IInternalUserProfileRepository, InternalUserProfileRepository>();
        #endregion

        #region Audit
        services.AddScoped<IAuditLogRepository, AuditLogRepository>();
        services.AddScoped<IAuditLogService, AuditLogService>();
        #endregion


        #region Lookup
        services.AddScoped<ILookupRepository, LookupRepository>();
        services.AddScoped<ISubLookupRepository, SubLookupRepository>();
        #endregion


        #region Economics
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IGroupRepository, GroupRepository>();

        # endregion

        #region Services
        services.AddScoped<ILectureRepository, LectureRepository>();
        services.AddScoped<IWorkshopRepository, WorkshopRepository>();
        services.AddScoped<IInformativeModificationRepository, InformativeModificationRepository>();
        services.AddScoped<IApplicantDraftRepository, ApplicantDraftRepository>();
        services.AddScoped<IEventManagerRepository, EventManagerRepository>();
        services.AddScoped<IApplicationInboxRequestRepository, ApplicationInboxRequestRepository>();
        services.Configure<ApplicationNumberConfiguration>(
            configuration.GetSection(nameof(ApplicationNumberConfiguration))
        );
        services.AddScoped<IApplicationNumberService, ApplicationNumberService>();
        services.AddScoped<IApplicationRequestSharedService, ApplicationRequestSharedService>();
        services.AddScoped<IServicesCalenderReader, ServicesCalenderReader>();
        services.AddScoped<IServicesCalenderModificationService, ServicesCalenderModificationService>();
        services.AddScoped<IRequestActionLogRepository, RequestActionLogRepository>();
        services.AddScoped<IInformativeRepository, InformativeRepository>();
        services.AddScoped<IInternshipModificationRepository, InternshipModificationRepository>();
        services.AddScoped<IInternshipRepository, InternshipRepository>();
        services.AddScoped<ICommercialRepository, CommercialRepository>();
        services.AddScoped<ICommercialModificationRepository, CommercialModificationRepository>();
        services.AddScoped<IConsumptiveRepository, ConsumptiveRepository>();
        services.AddScoped<IConsumptiveModificationRepository, ConsumptiveModificationRepository>();
        services.AddScoped<IVisaAttestationRepository, VisaAttestationRepository>();

        services.AddScoped<IAccompanyingCommercialRepository, AccompanyingCommercialRepository>();
        services.AddScoped<
            IAccompanyingCommercialModificationRepository,
            AccompanyingCommercialModificationRepository
        >();
        services.AddScoped<IAccompanyingConsumptiveRepository, AccompanyingConsumptiveRepository>();
        services.AddScoped<
            IAccompanyingConsumptiveModificationRepository,
            AccompanyingConsumptiveModificationRepository
        >();

        services.AddScoped<ISeminarRepository, SeminarRepository>();
        services.AddScoped<ISeminarModificationRepository, SeminarModificationRepository>();
        services.AddScoped<IReplyMessageRepository, ReplyMessageRepository>();
        services.AddScoped<IEventReportRepository, EventReportRepository>();
        #endregion

        #region Accounts
        services.AddScoped<ILinkedAccountRepository, LinkedAccountRepository>();
        services.AddScoped<ICompanyRepository, CompanyRepository>();
        services.AddScoped<ICapabilitiesHeadquarterRepository, CapabilitiesHeadquarterRepository>();
        services.AddScoped<IHallRepository, HallRepository>();
        services.AddScoped<IHallServiceRepository, HallServiceRepository>();
        services.AddScoped<IExternalSpeakerRepository, ExternalSpeakerRepository>();
        services.AddScoped<
            IProfessionalScientificHealthAssociationRepository,
            ProfessionalScientificHealthAssociationRepository
        >();
        services.AddScoped<ICharitableOrganizationsRepository, CharitableOrganizationsRepository>();

        #endregion

        #region WorkShopModification
        services.AddScoped<IWorkshopModificationRepository, WorkshopModificationRepository>();
        #endregion

        #region LectureModification
        services.AddScoped<ILectureModificationRepository, LectureModificationRepository>();
        #endregion

        #region Gathering
        services.AddScoped<IGatheringRepository, GatheringRepository>();
        services.AddScoped<IGatheringModificationRepository, GatheringModificationRepository>();
        #endregion
        #region confernece
        services.AddScoped<IConferenceRepository, ConferenceRepository>();
        services.AddScoped<IForumRepository, ForumRepository>();
        services.AddScoped<IConferenceModificationRepository, ConferenceModificationRepository>();
        services.AddScoped<IForumModificationRepository, ForumModificationRepository>();
        #endregion
        #region Cancellation
        services.AddScoped<ICancellationRepository, CancellationRepository>();
        #endregion

        #region Payments

        services.AddScoped<IServicePriceRepository, ServicePriceRepository>();
        services.AddScoped<IInvoiceRepository, InvoiceRepository>();
        services.AddScoped<IAccountPriceRepository, AccountPriceRepository>();
        #endregion

        services.AddScoped<INonObjectionRepository, NonObjectionRepository>();
        services.AddScoped<ISaudiMinistryCommerceService, SaudiMinistryCommerceService>();

        return services;
    }
}
