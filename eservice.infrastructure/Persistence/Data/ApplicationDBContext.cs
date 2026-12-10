using System.Data;
using AppAny.Quartz.EntityFrameworkCore.Migrations;
using AppAny.Quartz.EntityFrameworkCore.Migrations.SqlServer;
using core.Entities;
using Core.Entities;
using core.Entities.Accounts;
using core.Entities.Accounts.CapabilitiesHeadquarters;
using core.Entities.Accounts.CapabilitiesHeadquarters.Halls;
using core.Entities.Accounts.CharitableOrganizations;
using core.Entities.Accounts.Comapanies;
using core.Entities.Accounts.Governmentals;
using core.Entities.Accounts.ProfessionalScientificHealthAssociations;
using core.Entities.Accounts.Speakers;
using core.Entities.Accounts.TrainingCenters;
using Core.Entities.Admin.Lookup;
using Core.Entities.Admin.Setting;
using core.Entities.Audit;
using core.Entities.Auth;
using Core.Entities.Auth;
using core.Entities.EconomicClassification;
using core.Entities.Lookup;
using core.Entities.Master;
using core.Entities.NoteTemplate;
using core.Entities.Notification;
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
using core.Entities.Setting;
using Core.Entities.Setting;
using core.Entities.Setting.Links;
using core.Entities.Setting.SurveyDetails;
using core.Entities.Setting.SurveyTable;
using Core.Models.Auth;
using infra.Persistence.Configuration;
using Infrastructure.Persistence.Configuration;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Infrastructure.Persistence.Data;

public class ApplicationDBContext(
    IHttpContextAccessor httpContextAccessor,
    DbContextOptions<ApplicationDBContext> options
) : IdentityDbContext<ApplicationUser, ApplicationRole, string>(options)
{
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

    #region Auth
    public DbSet<UserProfile> UserProfile { get; set; }
    public DbSet<UserAuditing> UserAuditings { get; set; }
    public DbSet<UserSecurity> UserSecurities { get; set; }
    public DbSet<Privilege> Privilege { get; set; }
    public DbSet<UserLoginHistory> UserLoginHistories { get; set; }
    public DbSet<UserOtpHistory> UserOtpHistories { get; set; }
    public DbSet<InternalUserProfile> InternalUserProfile { get; set; }
    public DbSet<NafathCredential> NafathCredentials { get; set; }
    #endregion


    //public DbSet<classname> classname { get; set; }
    #region Lookup
    public DbSet<Nationality> Nationality { get; set; }
    public DbSet<Status> Status { get; set; }
    public DbSet<Country> Country { get; set; }
    public DbSet<City> City { get; set; }
    public DbSet<Region> Regions { get; set; }
    public DbSet<Nationality> Nationalities { get; set; }
    public DbSet<RoleActionDefault> RoleActionDefaults { get; set; }
    public DbSet<EventType> EventType { get; set; }
    public DbSet<Faq> Faq { get; set; }
    public DbSet<MessageType> MessageType { get; set; }

    public DbSet<LookUp> LookUp { get; set; }
    public DbSet<LookupType> LookupType { get; set; }
    public DbSet<SubLookup> SubLookup { get; set; }

    #endregion

    //#region Login
    //public DbSet<UserProfile> UserProfile { get; set; }
    // public  DbSet<Privilege> Privilege { get; set; }

    //#endregion

    #region Default Action
    public DbSet<DefaultAction> DefaultActions { get; set; }
    public DbSet<ProfileDefaultAction> ProfileDefaultActions { get; set; }

    #endregion

    #region Setting

    public DbSet<EnumMain> EnumMains { get; set; }
    public DbSet<EnumValue> EnumValues { get; set; }
    public DbSet<SocialMediaLinks> SocialMediaLinks { get; set; }
    public DbSet<MailTemplate> MailTemplate { get; set; }
    public DbSet<MailTemplateParameter> MailTemplateParameter { get; set; }
    public DbSet<Survey> Survey { get; set; }
    public DbSet<SurveyQuestion> SurveyQuestion { get; set; }
    public DbSet<SurveyResults> SurveyResults { get; set; }
    public DbSet<EntityType> EntityType { get; set; }
    public DbSet<Otp> OTPs { get; set; }
    public DbSet<SystemSetting> SystemSettings { get; set; }
    public DbSet<NonObjection> NonObjection { get; set; }

    #endregion

    #region Master
    public DbSet<AboutUs> AboutUs { get; set; }
    public DbSet<core.Entities.Master.TermsAndConditions> TermsAndConditions { get; set; }
    public DbSet<PrivacyPolicy> PrivacyPolicy { get; set; }
    public DbSet<ContactUs> ContactUs { get; set; }
    public DbSet<Rate> Rate { get; set; }
    public DbSet<Subscribe> Subscribe { get; set; }
    public DbSet<FeedBack> FeedBack { get; set; }
    public DbSet<FeedBackResult> FeedBackResult { get; set; }
    public DbSet<FeedBackQuestionChecked> FeedBackQuestionChecked { get; set; }
    public DbSet<Service> Service { get; set; }
    public DbSet<ServiceEntityType> ServiceEntityType { get; set; }
    public DbSet<SupportService> SupportService { get; set; }
    public DbSet<EventReport> EventReport { get; set; }
    #endregion

    #region EconomicClassification
    public DbSet<EconomicSection> EconomicSections { get; set; }
    public DbSet<ClassificationGroup> ClassificationGroup { get; set; }

    #endregion

    #region Services
    public DbSet<ApplicantDraft> ApplicantDrafts { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<EventManager> EventManagers { get; set; }
    public DbSet<LevelOfMediaCoverage> LevelOfMmediaCoverages { get; set; }
    public DbSet<Workshop> Workshops { get; set; }
    public DbSet<WorkshopHall> WorkshopHalls { get; set; }
    public DbSet<ApplicationInboxRequest> ApplicationInboxRequests { get; set; }
    public DbSet<ApplicationNumberCounter> ApplicationNumberCounters { get; set; }
    public DbSet<WorkshopModification> WorkshopModifications { get; set; }

    public DbSet<WorkshopModificationHall> WorkshopModificationHalls { get; set; }
    public DbSet<CancellationRequest> Cancellation { get; set; }
    public DbSet<VisaAttestationRequest> VisaAttestation { get; set; }
    public DbSet<NoteTemplate> NoteTemplates { get; set; }
    public DbSet<ReplyMessage> ReplyMessages { get; set; }
    public DbSet<ServiceAttachment> ServiceAttachments { get; set; }
    public DbSet<ServicesCalender> ServicesCalenders { get; set; }
    public DbSet<ServicesCalenderLog> ServicesCalenderLogs { get; set; }
    public DbSet<RequestActionLog> RequestActionLogs { get; set; }

    #region  Lecture
    public DbSet<Lecture> Lectures { get; set; }
    public DbSet<ExternalSpeaker> ExternalSpeaker { get; set; }
    public DbSet<LectureHall> LectureHalls { get; set; }

    public DbSet<LectureModification> LectureModifications { get; set; }

    public DbSet<LectureModificationHall> LectureModificationHalls { get; set; }
    #endregion


    #region Informative
    public DbSet<Informative> Informative { get; set; }
    public DbSet<InformativeHall> InformativeHall { get; set; }
    public DbSet<ProductServiceType> ProductServiceType { get; set; }

    public DbSet<InformativeModification> InformativeModification { get; set; }

    #endregion

    #region Commercial
    public DbSet<Commercial> Commercial { get; set; }
    public DbSet<CommercialHall> CommercialHall { get; set; }
    public DbSet<CommercialModification> CommercialModification { get; set; }
    public DbSet<CommercialModificationHall> CommercialModificationHall { get; set; }

    #endregion

    #region Consumptive
    public DbSet<Consumptive> Consumptive { get; set; }
    public DbSet<ConsumptiveHall> ConsumptiveHall { get; set; }
    public DbSet<ConsumptiveModification> ConsumptiveModification { get; set; }
    public DbSet<ConsumptiveModificationHall> ConsumptiveModificationHall { get; set; }

    #endregion

    #region AccompanyingCommercial
    public DbSet<AccompanyingCommercial> AccompanyingCommercial { get; set; }
    public DbSet<AccompanyingCommercialModificationHall> AccompanyingCommercialModificationHalls { get; set; }
    public DbSet<AccompanyingCommercialModification> AccompanyingCommercialModification { get; set; }

    #endregion
    #region AccompanyingConsumptive
    public DbSet<AccompanyingConsumptive> AccompanyingConsumptive { get; set; }
    public DbSet<AccompanyingConsumptiveModification> AccompanyingConsumptiveModification { get; set; }
    public DbSet<AccompanyingConsumptiveModificationHall> AccompanyingConsumptiveModificationHalls { get; set; }

    #endregion
    #region Forum
    public DbSet<Forum> Forum { get; set; }
    public DbSet<ForumModificationHall> ForumModificationHalls { get; set; }
    public DbSet<ForumModification> ForumModifications { get; set; }

    #endregion
    #region Conference
    public DbSet<Conference> Conference { get; set; }
    public DbSet<ConferenceModificationHall> ConferenceModificationHalls { get; set; }
    public DbSet<ConferenceModification> ConferenceModifications { get; set; }

    #endregion
    #region Seminar
    public DbSet<Seminar> Seminar { get; set; }
    public DbSet<SeminarModification> SeminarModification { get; set; }
    public DbSet<SeminarModificationHall> SeminarModificationHalls { get; set; }

    #endregion
    #region Internship
    public DbSet<Internship> Internships { get; set; }
    public DbSet<InternshipHall> InternshipHalls { get; set; }
    public DbSet<InternshipMediaCoverageLevel> InternshipLevelOfMediaCoverages { get; set; }
    public DbSet<InternshipModification> InternshipModifications { get; set; }
    public DbSet<InternshipModificationHall> InternshipModificationHalls { get; set; }

    #endregion

    #region Gathering
    public DbSet<Gathering> Gatherings { get; set; }
    public DbSet<GatheringHall> GatheringHalls { get; set; }
    public DbSet<GatheringMediaCoverageLevel> GatheringLevelOfMediaCoverages { get; set; }
    public DbSet<GatheringModification> GatheringModifications { get; set; }
    public DbSet<GatheringModificationHall> GatheringModificationHalls { get; set; }

    #endregion
    #endregion

    #region Accounts
    public DbSet<Company> Companies { get; set; }
    public DbSet<LinkedAccount> LinkedAccounts { get; set; }
    public DbSet<CapabilitiesHeadquarter> CapabilitiesHeadquarters { get; set; }
    public DbSet<HallFeature> HallFeatures { get; set; }
    public DbSet<Hall> Halls { get; set; }
    public DbSet<HallGallery> HallGalleries { get; set; }
    public DbSet<HallService> HallServices { get; set; }
    public DbSet<core.Entities.Accounts.Speakers.Speaker> Speakers { get; set; }
    public DbSet<SpeakerEvent> SpeakerEvents { get; set; }
    public DbSet<SubEnumValue> SubEnumValues { get; set; }
    public DbSet<Governmental> Governmentals { get; set; }
    public DbSet<ProfessionalScientificHealthAssociation> ProfessionalScientificHealthAssociations { get; set; }
    public DbSet<CharitableOrganization> charitableOrganizations { get; set; }
    public DbSet<TrainingCenter> TrainingCenters { get; set; }

    #endregion

    #region Payments
    public DbSet<Invoice> Invoices { get; set; }
    public DbSet<ServicePrice> ServicePrices { get; set; }
    public DbSet<AccountPrice> AccountPrices { get; set; }
    #endregion
    #region Log

    public DbSet<InformativeChangeLog> InformativeChangeLogs { get; set; }
    public DbSet<LogFieldsTranslation> LogFieldsTranslations { get; set; }

    #endregion
    #region Audit
    public DbSet<NotificationAudit> NotificationAudits { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }

    #endregion

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.AddQuartz(builder => builder.UseSqlServer(schema: "quartz"));

        builder.ApplyConfiguration(new StatusConfiguration());
        builder.ApplyConfiguration(new ApplicationUserConfiguration());
        builder.ApplyConfiguration(new ApplicationRoleConfiguration());
        builder.ApplyConfiguration(new EnumMainConfiguration());
        builder.ApplyConfiguration(new EnumValueConfiguration());
        builder.ApplyConfiguration(new DefaultActionConfiguration());
        builder.ApplyConfiguration(new UserProfileConfiguration());
        builder.ApplyConfiguration(new RoleActionDefaultConfiguration());
        builder.ApplyConfiguration(new CountryConfiguration());
        builder.ApplyConfiguration(new FeedBackQuestionCheckedConfiguration());
        builder.ApplyConfiguration(new MessgaeTypeConfiguration());
        builder.ApplyConfiguration(new MailTemplateConfiguration());
        builder.ApplyConfiguration(new PrivilegeConfiguration());
        builder.ApplyConfiguration(new UserAuditingConfiguration());
        builder.ApplyConfiguration(new UserSecurityConfiguration());
        builder.ApplyConfiguration(new UserLoginHistoryConfiguration());
        builder.ApplyConfiguration(new UserOtpHistoryConfiguration());
        builder.ApplyConfiguration(new LookupTypeConfiguration());
        builder.ApplyConfiguration(new SystemSettingsConfiguration());
        builder.ApplyConfiguration(new EntityTypeConfiguration());
        builder.ApplyConfiguration(new ServiceEntityTypeConfiguration());
        builder.ApplyConfiguration(new ServiceConfiguration());
        builder.ApplyConfiguration(new CompanyActivityConfiguration());
        builder.ApplyConfiguration(new SupportServiceConfiguration());
        builder.ApplyConfiguration(new ApplicantDraftConfiguration());
        builder.ApplyConfiguration(new WorkshopConfiguration());
        builder.ApplyConfiguration(new LectureConfiguration());
        builder.ApplyConfiguration(new EventManagerConfiguration());
        builder.ApplyConfiguration(new HallConfiguration());
        builder.ApplyConfiguration(new LevelOfMmediaCoverageConfiguration());
        builder.ApplyConfiguration(new CategoryConfiguration());
        builder.ApplyConfiguration(new InternalUserProfileConfiguration());
        builder.ApplyConfiguration(new InformativeConfiguration());
        builder.ApplyConfiguration(new InformativeModificationConfiguration());
        builder.ApplyConfiguration(new WorkshopModificationConfiguration());
        builder.ApplyConfiguration(new LectureModificationConfiguration());
        builder.ApplyConfiguration(new GatheringConfiguration());
        builder.ApplyConfiguration(new GatheringModificationConfiguration());
        builder.ApplyConfiguration(new ApplicationInboxRequestConfiguration());
        builder.ApplyConfiguration(new ApplicationNumberCounterConfiguration());
        builder.ApplyConfiguration(new LogFieldsTranslationConfiguration());
        builder.ApplyConfiguration(new RequestActionLogConfiguration());
        builder.ApplyConfiguration(new InternshipModificationConfiguration());
        builder.ApplyConfiguration(new InternshipLevelOfMediaCoverageConfiguration());
        builder.ApplyConfiguration(new InternshipConfiguration());
        builder.ApplyConfiguration(new SpeakerEventConfiguration());
        builder.ApplyConfiguration(new SpeakerConfiguration());
        builder.ApplyConfiguration(new CommercialModificationConfiguration());
        builder.ApplyConfiguration(new CommercialConfiguration());
        builder.ApplyConfiguration(new ExternalSpeakerConfiguration());
        builder.ApplyConfiguration(new ServicePriceConfiguration());
        builder.ApplyConfiguration(new ConsumptiveModificationConfiguration());
        builder.ApplyConfiguration(new ConsumptiveConfiguration());
        builder.ApplyConfiguration(new AccompanyingConsumptiveConfiguration());
        builder.ApplyConfiguration(new AccompanyingCommercialConfiguration());
        builder.ApplyConfiguration(new SeminarConfiguration());
        builder.ApplyConfiguration(new ForumConfiguration());
        builder.ApplyConfiguration(new ConferenceConfiguration());
        builder.ApplyConfiguration(new AccompanyingCommercialModificationConfiguration());
        builder.ApplyConfiguration(new AccompanyingConsumptiveModificationConfiguration());
        builder.ApplyConfiguration(new ConferenceModificationConfiguration());
        builder.ApplyConfiguration(new ForumModificationConfiguration());
        builder.ApplyConfiguration(new SeminarModificationConfiguration());
        builder.ApplyConfiguration(new CapabilitiesHeadquarterConfiguration());
        builder.ApplyConfiguration(new GovernmentalConfiguration());
        builder.ApplyConfiguration(new InvoiceConfiguration());
        builder.ApplyConfiguration(new AccountPriceConfiguration());
        builder.ApplyConfiguration(new TrainingCenterConfiguration());

        builder.ApplyCustomRelationships();
        base.OnModelCreating(builder);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var changedEntities = ChangeTracker
            .Entries<TransactionEntityBase>()
            .Where(e => e.State is EntityState.Added or EntityState.Modified)
            .ToList();
        var notIdentityChangedEntities = ChangeTracker
            .Entries<NotIdentityTransactionEntityBase>()
            .Where(e => e.State == EntityState.Modified)
            .ToList();
        var notIdentityChangedEntities333 = ChangeTracker
            .Entries<NotIdentityTransactionEntityBase>()
            .Where(e => e.State == EntityState.Deleted)
            .ToList();
        if (changedEntities.Count > 0 || notIdentityChangedEntities.Count > 0)
        {
            var userId = _httpContextAccessor.HttpContext?.User.Claims.FirstOrDefault(c => c.Type == "uid")?.Value;
            var profileId = UserProfile.Where(p => p.FkUserId == userId).FirstOrDefault()?.Id;
            foreach (var entityEntry in changedEntities)
            {
                if (entityEntry.State == EntityState.Added)
                {
                    // Init-only property or indexer 'TransactionEntityBase.CreationUserId' can only be assigned in an object initializer, or on 'this' or 'base' in an instance constructor or an 'init' accessor.
                    if (entityEntry.Entity is not ServicesCalenderLog || entityEntry.Entity.CreationUserId is null)
                        entityEntry.Entity.CreationUserId = profileId;
                    entityEntry.Entity.CreationDate = DateTime.UtcNow;
                }
                else if (entityEntry.State == EntityState.Modified)
                {
                    entityEntry.Entity.LastUpdateUserId = profileId;
                    entityEntry.Entity.LastUpdateDate = DateTime.UtcNow;
                }
            }
            foreach (var entityEntry in notIdentityChangedEntities)
            {
                entityEntry.Entity.LastUpdateUserId = profileId;
                entityEntry.Entity.LastUpdateDate = DateTime.UtcNow;
            }
        }
        return await base.SaveChangesAsync(cancellationToken);
    }

    #region for migrate apis
    public bool SkipAuditInterceptor { get; private set; }

    public async Task<int> SaveChangesAsyncForServicesMigrate(CancellationToken cancellationToken = default)
    {
        SkipAuditInterceptor = true;

        try
        {
            return await base.SaveChangesAsync(cancellationToken);
        }
        finally
        {
            SkipAuditInterceptor = false;
        }
    }
    #endregion
}
