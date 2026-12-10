using System.Reflection;
using Application.Common.Commands;
using Application.Common.Queries;
using core.Abstractions;
using core.Entities.Accounts;
using core.Entities.Accounts.CapabilitiesHeadquarters;
using core.Entities.Accounts.CapabilitiesHeadquarters.Halls;
using core.Entities.Accounts.Comapanies;
using Core.Entities.Admin.Lookup;
using Core.Entities.Admin.Setting;
using core.Entities.Auth;
using Core.Entities.Auth;
using core.Entities.EconomicClassification;
using core.Entities.Lookup;
using core.Entities.Master;
using core.Entities.NoteTemplate;
using core.Entities.services;
using core.Entities.Services;
using core.Entities.Services.CancellationRequest;
using core.Entities.Services.Meetings.Gatherings.Modification;
using core.Entities.Services.Meetings.Gatherings.New;
using core.Entities.Services.Meetings.Internships.Modification;
using core.Entities.Services.Meetings.Internships.New;
using core.Entities.Services.Meetings.Lecture.Modification;
using core.Entities.Services.Meetings.Lecture.New;
using core.Entities.Services.Meetings.Workshops;
using core.Entities.Services.Meetings.Workshops.Modification;
using core.Entities.Setting;
using Core.Entities.Setting;
using core.Entities.Setting.SurveyDetails;
using core.Entities.Setting.SurveyTable;
using Core.FilterParamsModels;
using core.FilterParamsModels.Accounts.CapabilitiesHeadquarters;
using core.FilterParamsModels.Accounts.Companies;
using core.FilterParamsModels.Accounts.Halls;
using core.FilterParamsModels.Accounts.LinkedAccounts;
using core.FilterParamsModels.Auth;
using core.FilterParamsModels.EconomicClassification;
using core.FilterParamsModels.Login;
using core.FilterParamsModels.Lookup;
using core.FilterParamsModels.Master;
using Core.FilterParamsModels.Master;
using core.FilterParamsModels.Setting;
using core.FilterParamsModels.Setting.SurveyDetails;
using core.Models.Accounts.CapabilitiesHeadquarters.Halls;
using core.Models.Accounts.CapabilitiesHeadquarters.WriteModels;
using core.Models.Admin.Lookup;
using Core.Models.Admin.Lookup;
using core.Models.Admin.Master;
using Core.Models.Admin.Master;
using core.Models.Auth;
using Core.Models.Auth;
using core.Models.EconomicClassification;
using Core.Models.Generic;
using core.Models.Login;
using Core.Models.Login;
using core.Models.NoteTemplate;
using core.Models.Orders;
using core.Models.ReplyMessages;
using core.Models.services;
using core.Models.Services.Exhibition.Commercials.New.WriteModels;
using core.Models.Services.Exhibition.Consumptives.New.WriteModels;
using core.Models.services.Exhibition.Informatives;
using core.Models.Services.Meetings.Gatherings.Modification.WriteModels;
using core.Models.Services.Meetings.Gatherings.New.ReadModels;
using core.Models.Services.Meetings.Gatherings.New.WriteModels;
using core.Models.Services.Meetings.Internships.Modification.WriteModels;
using core.Models.Services.Meetings.Internships.New.ReadModels;
using core.Models.Services.Meetings.Internships.New.WriteModels;
using core.Models.services.Meetings.Lectures.New.WriteModels;
using core.Models.Services.Meetings.Workshops.Modification.WriteModels;
using core.Models.services.Meetings.Workshops.New.WriteModels;
using core.Models.Services.Summit.AccompanyingCommercial.New;
using core.Models.Services.Summit.AccompanyingConsumptives;
using core.Models.Services.Summit.Conferences;
using core.Models.Services.Summit.Forums;
using core.Models.Services.Summit.Seminars;
using core.Models.Setting;
using Core.Models.Setting;
using core.Models.Setting.SurveyDetails;
using core.Models.SharedModels.Response.GetPagedResult;
using core.Resilience.Tahseel;
using Core.SharedModels.Response;
using FluentValidation;
using FluentValidation.AspNetCore;
using infra.Repository.Modules.Accounts.Governmentals;
using infra.Repository.Modules.Accounts.TrainingCenters;
using infra.Repository.Modules.Authentication.NafathCredentials;
using infra.Repository.Modules.Payments.ServicePrices;
using infra.Repository.Modules.Services.Meetings.Internships.Modification;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Quartz;
using Quartz.AspNetCore;
using Quartz.Impl.AdoJobStore;
using Services.Generic.CQRS;
using services.Generic.CQRS.Queries.GetActive;
using services.Generic.CQRS.Queries.GetAll;
using services.Generic.CQRS.Queries.GetAllWithComma;
using services.Generic.CQRS.Queries.GetDraft;
using services.Generic.CQRS.Queries.GetPaged;
using services.Generic.CQRS.Queries.GetPagingSP;
using services.Generic.CQRS.Queries.GetWithPaging;
using services.Generic.CQRS.Queries.Lookup;
using services.Modules.Payments.Invoices.Queries.GetExpiredInvoice;
using services.Modules.Payments.Invoices.Strategies.InvoiceFeesCalculation;
using services.Modules.Payments.Invoices.Strategies.InvoiceFeesCalculation.Cancellation;
using services.Modules.Payments.Invoices.Strategies.InvoiceFeesCalculation.Modification;
using services.Modules.Payments.Invoices.Strategies.InvoiceFeesCalculation.New;
using services.Modules.Payments.Invoices.Strategies.InvoiceFeesCalculation.Providers;
using services.Modules.services.Shared.Guards.Creation;
using services.Templates;
using ServiceTable = core.Entities.Master.Service;

namespace Application;

// Class فاضي للـ Assembly scanning
public static class ApplicationDependencies
{
    public static IServiceCollection RegisterApplication(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddMediatR(async cfg =>
            cfg.RegisterServicesFromAssemblies(Assembly.GetExecutingAssembly(), typeof(IEntityMarker).Assembly)
        );
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        services.AddFluentValidationAutoValidation(options =>
        {
            options.DisableDataAnnotationsValidation = true;
        });

        services.AddQuartz(cfg =>
        {
            // Every row in the shared quartz.QRTZ_ tables belongs to a scheduler name, and every application started
            // with the same name competes for the same triggers. A machine that points at a shared database (e.g.
            // a laptop on the testing DB) sets its own name in Quartz:quartz.scheduler.instanceName to run only its
            // own jobs. Absent, it stays "QuartzScheduler", the name all existing rows use.
            var schedulerName = configuration["Quartz:quartz.scheduler.instanceName"];
            cfg.SchedulerName = string.IsNullOrWhiteSpace(schedulerName) ? "QuartzScheduler" : schedulerName.Trim();

            cfg.UsePersistentStore(options =>
            {
                options.UseSqlServer(cfg =>
                {
                    cfg.UseDriverDelegate<SqlServerDelegate>();
                    cfg.ConnectionString = configuration.GetConnectionString("myConnection");
                    cfg.TablePrefix = "quartz.QRTZ_";
                });
                options.UseNewtonsoftJsonSerializer();
                options.UseProperties = true;
                options.PerformSchemaValidation = true;
            });
        });
        services.AddQuartzServer(cfg => cfg.WaitForJobsToComplete = true);
        services.AddScoped<IApplicationInboxRequestCreationPolicyGuard, ApplicationInboxRequestCreationPolicyGuard>();
        services.AddScoped<SMSTemplates>();
        services.AddScoped<IGovernmentalRepository, GovernmentalRepository>();
        services.AddScoped<ITrainingCenterRepository, TrainingCenterRepository>();
        services.AddScoped<INafathCredentialRepository, NafathCredentialRepository>();
        #region Payemnts
        services.AddScoped<IInvoiceFeeStrategyFactory, InvoiceFeeStrategyFactory>();
        services.AddScoped<IInvoiceFeeStrategy, NewInvoiceFeeStrategy>();
        services.AddScoped<IInvoiceFeeStrategy, ModificationInvoiceFeeStrategy>();
        services.AddScoped<IInvoiceFeeStrategy, CancellationInvoiceFeeStrategy>();

        services.AddScoped<IModificationFeeContextResolver, ModificationFeeContextResolver>();
        services.AddScoped<IConsumptiveInvoiceDataProvider, ConsumptiveInvoiceDataProvider>();
        services.AddScoped<ExpiredInvoiceFinder>();

        services.AddSingleton<IReservationPeriodCalculator>(_ => new WeeklyReservationPeriodCalculator(daysPerUnit: 7));

        services.AddSingleton<
            IReservationModificationPricingRule,
            DeltaIncreaseOnlyReservationModificationPricingRule
        >();
        #endregion
        services.AddScoped<IInternshipModificationRepository, InternshipModificationRepository>();
        services.AddScoped<IServicePriceRepository, ServicePriceRepository>();
        #region CapabilitiesHeadquarter
        services.AddScoped<
            IRequestHandler<
                GetAllEntitiesQuery<CapabilitiesHeadquarter, WriteCapabilitiesHeadquarterModel>,
                IEnumerable<WriteCapabilitiesHeadquarterModel>
            >,
            GetAllEntitiesHandler<CapabilitiesHeadquarter, WriteCapabilitiesHeadquarterModel>
        >();
        services.AddScoped<
            IRequestHandler<
                GetActiveQuery<CapabilitiesHeadquarter, WriteCapabilitiesHeadquarterModel>,
                IEnumerable<WriteCapabilitiesHeadquarterModel>
            >,
            GetActiveHandler<CapabilitiesHeadquarter, WriteCapabilitiesHeadquarterModel>
        >();

        services.AddScoped<
            IRequestHandler<
                GetAllWithCommaQuery<
                    CapabilitiesHeadquarter,
                    WriteCapabilitiesHeadquarterModel,
                    CapabilitiesHeadquarterFilterParams
                >,
                string
            >,
            GetAllWithCommaHandler<
                CapabilitiesHeadquarter,
                WriteCapabilitiesHeadquarterModel,
                CapabilitiesHeadquarterFilterParams
            >
        >();

        services.AddScoped<
            IRequestHandler<
                GetEntityByIdQuery<CapabilitiesHeadquarter, WriteCapabilitiesHeadquarterModel>,
                WriteCapabilitiesHeadquarterModel
            >,
            GetEntityByIdHandler<CapabilitiesHeadquarter, WriteCapabilitiesHeadquarterModel>
        >();

        services.AddScoped<
            IRequestHandler<
                GetPagedQuery<CapabilitiesHeadquarter, WriteCapabilitiesHeadquarterModel>,
                PagedResult<WriteCapabilitiesHeadquarterModel>
            >,
            GetPagedHandler<CapabilitiesHeadquarter, WriteCapabilitiesHeadquarterModel>
        >();

        services.AddScoped<
            IRequestHandler<
                GetWithPagingSPQuery<
                    CapabilitiesHeadquarter,
                    WriteCapabilitiesHeadquarterModel,
                    CapabilitiesHeadquarterFilterParams
                >,
                string
            >,
            GetWithPagingSPHandler<
                CapabilitiesHeadquarter,
                WriteCapabilitiesHeadquarterModel,
                CapabilitiesHeadquarterFilterParams
            >
        >();

        services.AddScoped<
            IRequestHandler<
                GetEntitiesWithPagingQuery<
                    CapabilitiesHeadquarter,
                    WriteCapabilitiesHeadquarterModel,
                    CapabilitiesHeadquarterFilterParams
                >,
                PaginatedResult<WriteCapabilitiesHeadquarterModel>
            >,
            GetEntitiesWithPagingHandler<
                CapabilitiesHeadquarter,
                WriteCapabilitiesHeadquarterModel,
                CapabilitiesHeadquarterFilterParams
            >
        >();

        services.AddScoped<
            IRequestHandler<
                UpdateEntityCommand<CapabilitiesHeadquarter, WriteCapabilitiesHeadquarterModel>,
                WriteCapabilitiesHeadquarterModel
            >,
            UpdateEntityHandler<CapabilitiesHeadquarter, WriteCapabilitiesHeadquarterModel>
        >();

        services.AddScoped<
            IRequestHandler<
                DeleteEntityCommand<CapabilitiesHeadquarter, WriteCapabilitiesHeadquarterModel>,
                WriteCapabilitiesHeadquarterModel
            >,
            DeleteEntityHandler<CapabilitiesHeadquarter, WriteCapabilitiesHeadquarterModel>
        >();

        services.AddScoped<
            IRequestHandler<
                CreateEntityCommand<CapabilitiesHeadquarter, WriteCapabilitiesHeadquarterModel>,
                WriteCapabilitiesHeadquarterModel
            >,
            CreateEntityHandler<CapabilitiesHeadquarter, WriteCapabilitiesHeadquarterModel>
        >();

        services.AddScoped<
            IRequestHandler<
                LookupQuery<CapabilitiesHeadquarter, WriteCapabilitiesHeadquarterModel>,
                IEnumerable<BaseLookupModel>
            >,
            LookupQueryHandler<CapabilitiesHeadquarter, WriteCapabilitiesHeadquarterModel>
        >();
        #endregion

        #region Company
        services.AddScoped<
            IRequestHandler<GetAllEntitiesQuery<Company, CompanyModel>, IEnumerable<CompanyModel>>,
            GetAllEntitiesHandler<Company, CompanyModel>
        >();

        services.AddScoped<
            IRequestHandler<GetActiveQuery<Company, CompanyModel>, IEnumerable<CompanyModel>>,
            GetActiveHandler<Company, CompanyModel>
        >();

        services.AddScoped<
            IRequestHandler<GetAllWithCommaQuery<Company, CompanyModel, CompanyFilterParams>, string>,
            GetAllWithCommaHandler<Company, CompanyModel, CompanyFilterParams>
        >();

        services.AddScoped<
            IRequestHandler<GetEntityByIdQuery<Company, CompanyModel>, CompanyModel>,
            GetEntityByIdHandler<Company, CompanyModel>
        >();

        services.AddScoped<
            IRequestHandler<GetEntityByIdQuery<Company, CompanyModel>, CompanyModel>,
            GetEntityByIdHandler<Company, CompanyModel>
        >();
        services.AddScoped<
            IRequestHandler<GetPagedQuery<Company, CompanyModel>, PagedResult<CompanyModel>>,
            GetPagedHandler<Company, CompanyModel>
        >();
        services.AddScoped<
            IRequestHandler<GetPagedQuery<Gathering, Gathering>, PagedResult<Gathering>>,
            GetPagedHandler<Gathering, Gathering>
        >();
        services.AddScoped<
            IRequestHandler<GetWithPagingSPQuery<Company, CompanyModel, CompanyFilterParams>, string>,
            GetWithPagingSPHandler<Company, CompanyModel, CompanyFilterParams>
        >();

        services.AddScoped<
            IRequestHandler<
                GetEntitiesWithPagingQuery<Company, CompanyModel, CompanyFilterParams>,
                PaginatedResult<CompanyModel>
            >,
            GetEntitiesWithPagingHandler<Company, CompanyModel, CompanyFilterParams>
        >();
        services.AddScoped<
            IRequestHandler<LookupQuery<Company, CompanyModel>, IEnumerable<BaseLookupModel>>,
            LookupQueryHandler<Company, CompanyModel>
        >();

        services.AddScoped<
            IRequestHandler<CreateEntityCommand<Company, CompanyModel>, CompanyModel>,
            CreateEntityHandler<Company, CompanyModel>
        >();

        services.AddScoped<
            IRequestHandler<UpdateEntityCommand<Company, CompanyModel>, CompanyModel>,
            UpdateEntityHandler<Company, CompanyModel>
        >();

        services.AddScoped<
            IRequestHandler<DeleteEntityCommand<Company, CompanyModel>, CompanyModel>,
            DeleteEntityHandler<Company, CompanyModel>
        >();

        #endregion

        #region Halls
        services.AddScoped<
            IRequestHandler<GetAllEntitiesQuery<Hall, HallModel>, IEnumerable<HallModel>>,
            GetAllEntitiesHandler<Hall, HallModel>
        >();
        services.AddScoped<
            IRequestHandler<GetActiveQuery<Hall, HallModel>, IEnumerable<HallModel>>,
            GetActiveHandler<Hall, HallModel>
        >();
        services.AddScoped<
            IRequestHandler<GetAllWithCommaQuery<Hall, HallModel, HallFilterParams>, string>,
            GetAllWithCommaHandler<Hall, HallModel, HallFilterParams>
        >();
        services.AddScoped<
            IRequestHandler<GetEntityByIdQuery<Hall, HallModel>, HallModel>,
            GetEntityByIdHandler<Hall, HallModel>
        >();
        services.AddScoped<
            IRequestHandler<GetPagedQuery<Hall, HallModel>, PagedResult<HallModel>>,
            GetPagedHandler<Hall, HallModel>
        >();
        services.AddScoped<
            IRequestHandler<GetWithPagingSPQuery<Hall, HallModel, HallFilterParams>, string>,
            GetWithPagingSPHandler<Hall, HallModel, HallFilterParams>
        >();
        services.AddScoped<
            IRequestHandler<GetEntitiesWithPagingQuery<Hall, HallModel, HallFilterParams>, PaginatedResult<HallModel>>,
            GetEntitiesWithPagingHandler<Hall, HallModel, HallFilterParams>
        >();
        services.AddScoped<
            IRequestHandler<LookupQuery<Hall, HallModel>, IEnumerable<BaseLookupModel>>,
            LookupQueryHandler<Hall, HallModel>
        >();
        services.AddScoped<
            IRequestHandler<CreateEntityCommand<Hall, HallModel>, HallModel>,
            CreateEntityHandler<Hall, HallModel>
        >();
        services.AddScoped<
            IRequestHandler<UpdateEntityCommand<Hall, HallModel>, HallModel>,
            UpdateEntityHandler<Hall, HallModel>
        >();
        services.AddScoped<
            IRequestHandler<DeleteEntityCommand<Hall, HallModel>, HallModel>,
            DeleteEntityHandler<Hall, HallModel>
        >();

        #endregion

        #region LinkedAccount
        services.AddScoped<
            IRequestHandler<GetAllEntitiesQuery<LinkedAccount, LinkedAccountModel>, IEnumerable<LinkedAccountModel>>,
            GetAllEntitiesHandler<LinkedAccount, LinkedAccountModel>
        >();
        services.AddScoped<
            IRequestHandler<GetActiveQuery<LinkedAccount, LinkedAccountModel>, IEnumerable<LinkedAccountModel>>,
            GetActiveHandler<LinkedAccount, LinkedAccountModel>
        >();
        services.AddScoped<
            IRequestHandler<GetAllWithCommaQuery<LinkedAccount, LinkedAccountModel, LinkedAccountFilterParams>, string>,
            GetAllWithCommaHandler<LinkedAccount, LinkedAccountModel, LinkedAccountFilterParams>
        >();
        services.AddScoped<
            IRequestHandler<GetEntityByIdQuery<LinkedAccount, LinkedAccountModel>, LinkedAccountModel>,
            GetEntityByIdHandler<LinkedAccount, LinkedAccountModel>
        >();

        services.AddScoped<
            IRequestHandler<GetPagedQuery<LinkedAccount, LinkedAccountModel>, PagedResult<LinkedAccountModel>>,
            GetPagedHandler<LinkedAccount, LinkedAccountModel>
        >();

        services.AddScoped<
            IRequestHandler<GetWithPagingSPQuery<LinkedAccount, LinkedAccountModel, LinkedAccountFilterParams>, string>,
            GetWithPagingSPHandler<LinkedAccount, LinkedAccountModel, LinkedAccountFilterParams>
        >();

        services.AddScoped<
            IRequestHandler<
                GetEntitiesWithPagingQuery<LinkedAccount, LinkedAccountModel, LinkedAccountFilterParams>,
                PaginatedResult<LinkedAccountModel>
            >,
            GetEntitiesWithPagingHandler<LinkedAccount, LinkedAccountModel, LinkedAccountFilterParams>
        >();

        services.AddScoped<
            IRequestHandler<LookupQuery<LinkedAccount, LinkedAccountModel>, IEnumerable<BaseLookupModel>>,
            LookupQueryHandler<LinkedAccount, LinkedAccountModel>
        >();
        services.AddScoped<
            IRequestHandler<CreateEntityCommand<LinkedAccount, LinkedAccountModel>, LinkedAccountModel>,
            CreateEntityHandler<LinkedAccount, LinkedAccountModel>
        >();
        services.AddScoped<
            IRequestHandler<UpdateEntityCommand<LinkedAccount, LinkedAccountModel>, LinkedAccountModel>,
            UpdateEntityHandler<LinkedAccount, LinkedAccountModel>
        >();
        services.AddScoped<
            IRequestHandler<DeleteEntityCommand<LinkedAccount, LinkedAccountModel>, LinkedAccountModel>,
            DeleteEntityHandler<LinkedAccount, LinkedAccountModel>
        >();
        #endregion

        #region Lookup
        services.AddScoped<
            IRequestHandler<GetAllEntitiesQuery<LookUp, LookupModel>, IEnumerable<LookupModel>>,
            GetAllEntitiesHandler<LookUp, LookupModel>
        >();

        services.AddScoped<
            IRequestHandler<GetActiveQuery<LookUp, LookupModel>, IEnumerable<LookupModel>>,
            GetActiveHandler<LookUp, LookupModel>
        >();
        services.AddScoped<
            IRequestHandler<GetAllWithCommaQuery<LookUp, LookupModel, LookupFilterParams>, string>,
            GetAllWithCommaHandler<LookUp, LookupModel, LookupFilterParams>
        >();
        services.AddScoped<
            IRequestHandler<GetEntityByIdQuery<LookUp, LookupModel>, LookupModel>,
            GetEntityByIdHandler<LookUp, LookupModel>
        >();
        services.AddScoped<
            IRequestHandler<GetPagedQuery<LookUp, LookupModel>, PagedResult<LookupModel>>,
            GetPagedHandler<LookUp, LookupModel>
        >();
        services.AddScoped<
            IRequestHandler<GetWithPagingSPQuery<LookUp, LookupModel, LookupFilterParams>, string>,
            GetWithPagingSPHandler<LookUp, LookupModel, LookupFilterParams>
        >();
        services.AddScoped<
            IRequestHandler<
                GetEntitiesWithPagingQuery<LookUp, LookupModel, LookupFilterParams>,
                PaginatedResult<LookupModel>
            >,
            GetEntitiesWithPagingHandler<LookUp, LookupModel, LookupFilterParams>
        >();
        services.AddScoped<
            IRequestHandler<LookupQuery<LookUp, LookupModel>, IEnumerable<BaseLookupModel>>,
            LookupQueryHandler<LookUp, LookupModel>
        >();
        services.AddScoped<
            IRequestHandler<CreateEntityCommand<LookUp, LookupModel>, LookupModel>,
            CreateEntityHandler<LookUp, LookupModel>
        >();
        services.AddScoped<
            IRequestHandler<UpdateEntityCommand<LookUp, LookupModel>, LookupModel>,
            UpdateEntityHandler<LookUp, LookupModel>
        >();
        services.AddScoped<
            IRequestHandler<DeleteEntityCommand<LookUp, LookupModel>, LookupModel>,
            DeleteEntityHandler<LookUp, LookupModel>
        >();

        #endregion

        #region City
        services.AddScoped<
            IRequestHandler<GetAllEntitiesQuery<City, CityModel>, IEnumerable<CityModel>>,
            GetAllEntitiesHandler<City, CityModel>
        >();
        services.AddScoped<
            IRequestHandler<GetActiveQuery<City, CityModel>, IEnumerable<CityModel>>,
            GetActiveHandler<City, CityModel>
        >();
        services.AddScoped<
            IRequestHandler<GetAllWithCommaQuery<City, CityModel, CityFilterParams>, string>,
            GetAllWithCommaHandler<City, CityModel, CityFilterParams>
        >();
        services.AddScoped<
            IRequestHandler<GetEntityByIdQuery<City, CityModel>, CityModel>,
            GetEntityByIdHandler<City, CityModel>
        >();
        services.AddScoped<
            IRequestHandler<GetPagedQuery<City, CityModel>, PagedResult<CityModel>>,
            GetPagedHandler<City, CityModel>
        >();
        services.AddScoped<
            IRequestHandler<GetWithPagingSPQuery<City, CityModel, CityFilterParams>, string>,
            GetWithPagingSPHandler<City, CityModel, CityFilterParams>
        >();
        services.AddScoped<
            IRequestHandler<GetEntitiesWithPagingQuery<City, CityModel, CityFilterParams>, PaginatedResult<CityModel>>,
            GetEntitiesWithPagingHandler<City, CityModel, CityFilterParams>
        >();
        services.AddScoped<
            IRequestHandler<LookupQuery<City, CityModel>, IEnumerable<BaseLookupModel>>,
            LookupQueryHandler<City, CityModel>
        >();
        services.AddScoped<
            IRequestHandler<CreateEntityCommand<City, CityModel>, CityModel>,
            CreateEntityHandler<City, CityModel>
        >();
        services.AddScoped<
            IRequestHandler<UpdateEntityCommand<City, CityModel>, CityModel>,
            UpdateEntityHandler<City, CityModel>
        >();
        services.AddScoped<
            IRequestHandler<DeleteEntityCommand<City, CityModel>, CityModel>,
            DeleteEntityHandler<City, CityModel>
        >();
        #endregion

        #region LookupType
        services.AddScoped<
            IRequestHandler<GetAllEntitiesQuery<LookupType, LookupTypeModel>, IEnumerable<LookupTypeModel>>,
            GetAllEntitiesHandler<LookupType, LookupTypeModel>
        >();
        services.AddScoped<
            IRequestHandler<GetActiveQuery<LookupType, LookupTypeModel>, IEnumerable<LookupTypeModel>>,
            GetActiveHandler<LookupType, LookupTypeModel>
        >();
        services.AddScoped<
            IRequestHandler<GetAllWithCommaQuery<LookupType, LookupTypeModel, LookupTypeFilterParam>, string>,
            GetAllWithCommaHandler<LookupType, LookupTypeModel, LookupTypeFilterParam>
        >();
        services.AddScoped<
            IRequestHandler<GetEntityByIdQuery<LookupType, LookupTypeModel>, LookupTypeModel>,
            GetEntityByIdHandler<LookupType, LookupTypeModel>
        >();
        services.AddScoped<
            IRequestHandler<GetPagedQuery<LookupType, LookupTypeModel>, PagedResult<LookupTypeModel>>,
            GetPagedHandler<LookupType, LookupTypeModel>
        >();
        services.AddScoped<
            IRequestHandler<GetWithPagingSPQuery<LookupType, LookupTypeModel, LookupTypeFilterParam>, string>,
            GetWithPagingSPHandler<LookupType, LookupTypeModel, LookupTypeFilterParam>
        >();
        services.AddScoped<
            IRequestHandler<
                GetEntitiesWithPagingQuery<LookupType, LookupTypeModel, LookupTypeFilterParam>,
                PaginatedResult<LookupTypeModel>
            >,
            GetEntitiesWithPagingHandler<LookupType, LookupTypeModel, LookupTypeFilterParam>
        >();
        services.AddScoped<
            IRequestHandler<LookupQuery<LookupType, LookupTypeModel>, IEnumerable<BaseLookupModel>>,
            LookupQueryHandler<LookupType, LookupTypeModel>
        >();
        services.AddScoped<
            IRequestHandler<CreateEntityCommand<LookupType, LookupTypeModel>, LookupTypeModel>,
            CreateEntityHandler<LookupType, LookupTypeModel>
        >();
        services.AddScoped<
            IRequestHandler<UpdateEntityCommand<LookupType, LookupTypeModel>, LookupTypeModel>,
            UpdateEntityHandler<LookupType, LookupTypeModel>
        >();
        services.AddScoped<
            IRequestHandler<DeleteEntityCommand<LookupType, LookupTypeModel>, LookupTypeModel>,
            DeleteEntityHandler<LookupType, LookupTypeModel>
        >();

        #endregion

        #region Status
        services.AddScoped<
            IRequestHandler<GetAllEntitiesQuery<Status, StatusModel>, IEnumerable<StatusModel>>,
            GetAllEntitiesHandler<Status, StatusModel>
        >();
        services.AddScoped<
            IRequestHandler<GetActiveQuery<Status, StatusModel>, IEnumerable<StatusModel>>,
            GetActiveHandler<Status, StatusModel>
        >();
        services.AddScoped<
            IRequestHandler<GetAllWithCommaQuery<Status, StatusModel, StatusFilterParams>, string>,
            GetAllWithCommaHandler<Status, StatusModel, StatusFilterParams>
        >();
        services.AddScoped<
            IRequestHandler<GetEntityByIdQuery<Status, StatusModel>, StatusModel>,
            GetEntityByIdHandler<Status, StatusModel>
        >();
        services.AddScoped<
            IRequestHandler<GetEntityByIdQuery<Status, StatusModel>, StatusModel>,
            GetEntityByIdHandler<Status, StatusModel>
        >();
        services.AddScoped<
            IRequestHandler<GetPagedQuery<Status, StatusModel>, PagedResult<StatusModel>>,
            GetPagedHandler<Status, StatusModel>
        >();
        services.AddScoped<
            IRequestHandler<GetWithPagingSPQuery<Status, StatusModel, StatusFilterParams>, string>,
            GetWithPagingSPHandler<Status, StatusModel, StatusFilterParams>
        >();
        services.AddScoped<
            IRequestHandler<
                GetEntitiesWithPagingQuery<Status, StatusModel, StatusFilterParams>,
                PaginatedResult<StatusModel>
            >,
            GetEntitiesWithPagingHandler<Status, StatusModel, StatusFilterParams>
        >();
        services.AddScoped<
            IRequestHandler<LookupQuery<Status, StatusModel>, IEnumerable<BaseLookupModel>>,
            LookupQueryHandler<Status, StatusModel>
        >();
        services.AddScoped<
            IRequestHandler<LookupQuery<Status, StatusModel>, IEnumerable<BaseLookupModel>>,
            LookupQueryHandler<Status, StatusModel>
        >();
        services.AddScoped<
            IRequestHandler<CreateEntityCommand<Status, StatusModel>, StatusModel>,
            CreateEntityHandler<Status, StatusModel>
        >();
        services.AddScoped<
            IRequestHandler<UpdateEntityCommand<Status, StatusModel>, StatusModel>,
            UpdateEntityHandler<Status, StatusModel>
        >();
        services.AddScoped<
            IRequestHandler<DeleteEntityCommand<Status, StatusModel>, StatusModel>,
            DeleteEntityHandler<Status, StatusModel>
        >();
        services.AddScoped<
            IRequestHandler<DeleteEntityCommand<Status, StatusModel>, StatusModel>,
            DeleteEntityHandler<Status, StatusModel>
        >();

        #endregion

        #region SubLookup
        services.AddScoped<
            IRequestHandler<GetAllEntitiesQuery<SubLookup, SubLookupModel>, IEnumerable<SubLookupModel>>,
            GetAllEntitiesHandler<SubLookup, SubLookupModel>
        >();
        services.AddScoped<
            IRequestHandler<GetActiveQuery<SubLookup, SubLookupModel>, IEnumerable<SubLookupModel>>,
            GetActiveHandler<SubLookup, SubLookupModel>
        >();
        services.AddScoped<
            IRequestHandler<GetAllWithCommaQuery<SubLookup, SubLookupModel, SublookupFilterParams>, string>,
            GetAllWithCommaHandler<SubLookup, SubLookupModel, SublookupFilterParams>
        >();
        services.AddScoped<
            IRequestHandler<GetEntityByIdQuery<SubLookup, SubLookupModel>, SubLookupModel>,
            GetEntityByIdHandler<SubLookup, SubLookupModel>
        >();
        services.AddScoped<
            IRequestHandler<GetPagedQuery<SubLookup, SubLookupModel>, PagedResult<SubLookupModel>>,
            GetPagedHandler<SubLookup, SubLookupModel>
        >();
        services.AddScoped<
            IRequestHandler<GetWithPagingSPQuery<SubLookup, SubLookupModel, SublookupFilterParams>, string>,
            GetWithPagingSPHandler<SubLookup, SubLookupModel, SublookupFilterParams>
        >();
        services.AddScoped<
            IRequestHandler<
                GetEntitiesWithPagingQuery<SubLookup, SubLookupModel, SublookupFilterParams>,
                PaginatedResult<SubLookupModel>
            >,
            GetEntitiesWithPagingHandler<SubLookup, SubLookupModel, SublookupFilterParams>
        >();
        services.AddScoped<
            IRequestHandler<LookupQuery<SubLookup, SubLookupModel>, IEnumerable<BaseLookupModel>>,
            LookupQueryHandler<SubLookup, SubLookupModel>
        >();
        services.AddScoped<
            IRequestHandler<CreateEntityCommand<SubLookup, SubLookupModel>, SubLookupModel>,
            CreateEntityHandler<SubLookup, SubLookupModel>
        >();
        services.AddScoped<
            IRequestHandler<UpdateEntityCommand<SubLookup, SubLookupModel>, SubLookupModel>,
            UpdateEntityHandler<SubLookup, SubLookupModel>
        >();
        services.AddScoped<
            IRequestHandler<DeleteEntityCommand<SubLookup, SubLookupModel>, SubLookupModel>,
            DeleteEntityHandler<SubLookup, SubLookupModel>
        >();

        #endregion

        #region AboutUs
        services.AddScoped<
            IRequestHandler<GetAllEntitiesQuery<AboutUs, AboutUsModel>, IEnumerable<AboutUsModel>>,
            GetAllEntitiesHandler<AboutUs, AboutUsModel>
        >();
        services.AddScoped<
            IRequestHandler<GetActiveQuery<AboutUs, AboutUsModel>, IEnumerable<AboutUsModel>>,
            GetActiveHandler<AboutUs, AboutUsModel>
        >();
        services.AddScoped<
            IRequestHandler<GetAllWithCommaQuery<AboutUs, AboutUsModel, AboutUsFilterParams>, string>,
            GetAllWithCommaHandler<AboutUs, AboutUsModel, AboutUsFilterParams>
        >();

        services.AddScoped<
            IRequestHandler<GetEntityByIdQuery<AboutUs, AboutUsModel>, AboutUsModel>,
            GetEntityByIdHandler<AboutUs, AboutUsModel>
        >();
        services.AddScoped<
            IRequestHandler<GetPagedQuery<AboutUs, AboutUsModel>, PagedResult<AboutUsModel>>,
            GetPagedHandler<AboutUs, AboutUsModel>
        >();
        services.AddScoped<
            IRequestHandler<GetWithPagingSPQuery<AboutUs, AboutUsModel, AboutUsFilterParams>, string>,
            GetWithPagingSPHandler<AboutUs, AboutUsModel, AboutUsFilterParams>
        >();
        services.AddScoped<
            IRequestHandler<
                GetEntitiesWithPagingQuery<AboutUs, AboutUsModel, AboutUsFilterParams>,
                PaginatedResult<AboutUsModel>
            >,
            GetEntitiesWithPagingHandler<AboutUs, AboutUsModel, AboutUsFilterParams>
        >();
        services.AddScoped<
            IRequestHandler<LookupQuery<AboutUs, AboutUsModel>, IEnumerable<BaseLookupModel>>,
            LookupQueryHandler<AboutUs, AboutUsModel>
        >();
        services.AddScoped<
            IRequestHandler<CreateEntityCommand<AboutUs, AboutUsModel>, AboutUsModel>,
            CreateEntityHandler<AboutUs, AboutUsModel>
        >();
        services.AddScoped<
            IRequestHandler<UpdateEntityCommand<AboutUs, AboutUsModel>, AboutUsModel>,
            UpdateEntityHandler<AboutUs, AboutUsModel>
        >();

        services.AddScoped<
            IRequestHandler<DeleteEntityCommand<AboutUs, AboutUsModel>, AboutUsModel>,
            DeleteEntityHandler<AboutUs, AboutUsModel>
        >();

        #endregion

        #region ContactUs
        services.AddScoped<
            IRequestHandler<GetAllEntitiesQuery<ContactUs, ContactUsModel>, IEnumerable<ContactUsModel>>,
            GetAllEntitiesHandler<ContactUs, ContactUsModel>
        >();
        services.AddScoped<
            IRequestHandler<GetActiveQuery<ContactUs, ContactUsModel>, IEnumerable<ContactUsModel>>,
            GetActiveHandler<ContactUs, ContactUsModel>
        >();
        services.AddScoped<
            IRequestHandler<GetAllWithCommaQuery<ContactUs, ContactUsModel, ContactUsFilterParams>, string>,
            GetAllWithCommaHandler<ContactUs, ContactUsModel, ContactUsFilterParams>
        >();
        services.AddScoped<
            IRequestHandler<GetEntityByIdQuery<ContactUs, ContactUsModel>, ContactUsModel>,
            GetEntityByIdHandler<ContactUs, ContactUsModel>
        >();
        services.AddScoped<
            IRequestHandler<GetPagedQuery<ContactUs, ContactUsModel>, PagedResult<ContactUsModel>>,
            GetPagedHandler<ContactUs, ContactUsModel>
        >();
        services.AddScoped<
            IRequestHandler<GetWithPagingSPQuery<ContactUs, ContactUsModel, ContactUsFilterParams>, string>,
            GetWithPagingSPHandler<ContactUs, ContactUsModel, ContactUsFilterParams>
        >();
        services.AddScoped<
            IRequestHandler<
                GetEntitiesWithPagingQuery<ContactUs, ContactUsModel, ContactUsFilterParams>,
                PaginatedResult<ContactUsModel>
            >,
            GetEntitiesWithPagingHandler<ContactUs, ContactUsModel, ContactUsFilterParams>
        >();
        services.AddScoped<
            IRequestHandler<LookupQuery<ContactUs, ContactUsModel>, IEnumerable<BaseLookupModel>>,
            LookupQueryHandler<ContactUs, ContactUsModel>
        >();
        services.AddScoped<
            IRequestHandler<CreateEntityCommand<ContactUs, ContactUsModel>, ContactUsModel>,
            CreateEntityHandler<ContactUs, ContactUsModel>
        >();

        services.AddScoped<
            IRequestHandler<UpdateEntityCommand<ContactUs, ContactUsModel>, ContactUsModel>,
            UpdateEntityHandler<ContactUs, ContactUsModel>
        >();
        services.AddScoped<
            IRequestHandler<DeleteEntityCommand<ContactUs, ContactUsModel>, ContactUsModel>,
            DeleteEntityHandler<ContactUs, ContactUsModel>
        >();

        #endregion

        #region Faqs
        services.AddScoped<
            IRequestHandler<GetAllEntitiesQuery<Faq, FaqModel>, IEnumerable<FaqModel>>,
            GetAllEntitiesHandler<Faq, FaqModel>
        >();
        services.AddScoped<
            IRequestHandler<GetActiveQuery<Faq, FaqModel>, IEnumerable<FaqModel>>,
            GetActiveHandler<Faq, FaqModel>
        >();
        services.AddScoped<
            IRequestHandler<GetAllWithCommaQuery<Faq, FaqModel, FaqFilterParams>, string>,
            GetAllWithCommaHandler<Faq, FaqModel, FaqFilterParams>
        >();
        services.AddScoped<
            IRequestHandler<GetEntityByIdQuery<Faq, FaqModel>, FaqModel>,
            GetEntityByIdHandler<Faq, FaqModel>
        >();
        services.AddScoped<
            IRequestHandler<GetPagedQuery<Faq, FaqModel>, PagedResult<FaqModel>>,
            GetPagedHandler<Faq, FaqModel>
        >();
        services.AddScoped<
            IRequestHandler<GetWithPagingSPQuery<Faq, FaqModel, FaqFilterParams>, string>,
            GetWithPagingSPHandler<Faq, FaqModel, FaqFilterParams>
        >();
        services.AddScoped<
            IRequestHandler<GetEntitiesWithPagingQuery<Faq, FaqModel, FaqFilterParams>, PaginatedResult<FaqModel>>,
            GetEntitiesWithPagingHandler<Faq, FaqModel, FaqFilterParams>
        >();
        services.AddScoped<
            IRequestHandler<LookupQuery<Faq, FaqModel>, IEnumerable<BaseLookupModel>>,
            LookupQueryHandler<Faq, FaqModel>
        >();
        services.AddScoped<
            IRequestHandler<CreateEntityCommand<Faq, FaqModel>, FaqModel>,
            CreateEntityHandler<Faq, FaqModel>
        >();
        services.AddScoped<
            IRequestHandler<UpdateEntityCommand<Faq, FaqModel>, FaqModel>,
            UpdateEntityHandler<Faq, FaqModel>
        >();
        services.AddScoped<
            IRequestHandler<DeleteEntityCommand<Faq, FaqModel>, FaqModel>,
            DeleteEntityHandler<Faq, FaqModel>
        >();

        #endregion

        #region FeedBack
        services.AddScoped<
            IRequestHandler<GetAllEntitiesQuery<FeedBack, FeedBackModel>, IEnumerable<FeedBackModel>>,
            GetAllEntitiesHandler<FeedBack, FeedBackModel>
        >();
        services.AddScoped<
            IRequestHandler<GetActiveQuery<FeedBack, FeedBackModel>, IEnumerable<FeedBackModel>>,
            GetActiveHandler<FeedBack, FeedBackModel>
        >();
        services.AddScoped<
            IRequestHandler<GetAllWithCommaQuery<FeedBack, FeedBackModel, FeedBackFilterParams>, string>,
            GetAllWithCommaHandler<FeedBack, FeedBackModel, FeedBackFilterParams>
        >();
        services.AddScoped<
            IRequestHandler<GetEntityByIdQuery<FeedBack, FeedBackModel>, FeedBackModel>,
            GetEntityByIdHandler<FeedBack, FeedBackModel>
        >();
        services.AddScoped<
            IRequestHandler<GetPagedQuery<FeedBack, FeedBackModel>, PagedResult<FeedBackModel>>,
            GetPagedHandler<FeedBack, FeedBackModel>
        >();
        services.AddScoped<
            IRequestHandler<GetPagedQuery<FeedBack, FeedBackModel>, PagedResult<FeedBackModel>>,
            GetPagedHandler<FeedBack, FeedBackModel>
        >();

        services.AddScoped<
            IRequestHandler<GetWithPagingSPQuery<FeedBack, FeedBackModel, FeedBackFilterParams>, string>,
            GetWithPagingSPHandler<FeedBack, FeedBackModel, FeedBackFilterParams>
        >();
        services.AddScoped<
            IRequestHandler<
                GetEntitiesWithPagingQuery<FeedBack, FeedBackModel, FeedBackFilterParams>,
                PaginatedResult<FeedBackModel>
            >,
            GetEntitiesWithPagingHandler<FeedBack, FeedBackModel, FeedBackFilterParams>
        >();
        services.AddScoped<
            IRequestHandler<LookupQuery<FeedBack, FeedBackModel>, IEnumerable<BaseLookupModel>>,
            LookupQueryHandler<FeedBack, FeedBackModel>
        >();

        services.AddScoped<
            IRequestHandler<CreateEntityCommand<FeedBack, FeedBackModel>, FeedBackModel>,
            CreateEntityHandler<FeedBack, FeedBackModel>
        >();
        services.AddScoped<
            IRequestHandler<UpdateEntityCommand<FeedBack, FeedBackModel>, FeedBackModel>,
            UpdateEntityHandler<FeedBack, FeedBackModel>
        >();

        services.AddScoped<
            IRequestHandler<UpdateEntityCommand<FeedBack, FeedBackModel>, FeedBackModel>,
            UpdateEntityHandler<FeedBack, FeedBackModel>
        >();
        services.AddScoped<
            IRequestHandler<DeleteEntityCommand<FeedBack, FeedBackModel>, FeedBackModel>,
            DeleteEntityHandler<FeedBack, FeedBackModel>
        >();

        #endregion

        #region FeedBackResult
        // GetAllEntitiesHandler<FeedBackResult, FeedBackResultModel>
        services.AddScoped<
            IRequestHandler<GetAllEntitiesQuery<FeedBackResult, FeedBackResultModel>, IEnumerable<FeedBackResultModel>>,
            GetAllEntitiesHandler<FeedBackResult, FeedBackResultModel>
        >();

        // GetActiveHandler<FeedBackResult, FeedBackResultModel>
        services.AddScoped<
            IRequestHandler<GetActiveQuery<FeedBackResult, FeedBackResultModel>, IEnumerable<FeedBackResultModel>>,
            GetActiveHandler<FeedBackResult, FeedBackResultModel>
        >();

        // GetAllWithCommaHandler<FeedBackResult, FeedBackResultModel, FeedBackResultFilterParams>
        services.AddScoped<
            IRequestHandler<
                GetAllWithCommaQuery<FeedBackResult, FeedBackResultModel, FeedBackResultFilterParams>,
                string
            >,
            GetAllWithCommaHandler<FeedBackResult, FeedBackResultModel, FeedBackResultFilterParams>
        >();

        // GetEntityByIdHandler<FeedBackResult, FeedBackResultModel>
        services.AddScoped<
            IRequestHandler<GetEntityByIdQuery<FeedBackResult, FeedBackResultModel>, FeedBackResultModel>,
            GetEntityByIdHandler<FeedBackResult, FeedBackResultModel>
        >();

        // GetPagedHandler<FeedBackResult, FeedBackResultModel>
        services.AddScoped<
            IRequestHandler<GetPagedQuery<FeedBackResult, FeedBackResultModel>, PagedResult<FeedBackResultModel>>,
            GetPagedHandler<FeedBackResult, FeedBackResultModel>
        >();

        // GetWithPagingSPHandler<FeedBackResult, FeedBackResultModel, FeedBackResultFilterParams>
        services.AddScoped<
            IRequestHandler<
                GetWithPagingSPQuery<FeedBackResult, FeedBackResultModel, FeedBackResultFilterParams>,
                string
            >,
            GetWithPagingSPHandler<FeedBackResult, FeedBackResultModel, FeedBackResultFilterParams>
        >();

        // GetEntitiesWithPagingHandler<FeedBackResult, FeedBackResultModel, FeedBackResultFilterParams>
        services.AddScoped<
            IRequestHandler<
                GetEntitiesWithPagingQuery<FeedBackResult, FeedBackResultModel, FeedBackResultFilterParams>,
                PaginatedResult<FeedBackResultModel>
            >,
            GetEntitiesWithPagingHandler<FeedBackResult, FeedBackResultModel, FeedBackResultFilterParams>
        >();

        // LookupQueryHandler<FeedBackResult, FeedBackResultModel>
        services.AddScoped<
            IRequestHandler<LookupQuery<FeedBackResult, FeedBackResultModel>, IEnumerable<BaseLookupModel>>,
            LookupQueryHandler<FeedBackResult, FeedBackResultModel>
        >();

        // CreateEntityHandler<FeedBackResult, FeedBackResultModel>
        services.AddScoped<
            IRequestHandler<CreateEntityCommand<FeedBackResult, FeedBackResultModel>, FeedBackResultModel>,
            CreateEntityHandler<FeedBackResult, FeedBackResultModel>
        >();

        // UpdateEntityHandler<FeedBackResult, FeedBackResultModel>
        services.AddScoped<
            IRequestHandler<UpdateEntityCommand<FeedBackResult, FeedBackResultModel>, FeedBackResultModel>,
            UpdateEntityHandler<FeedBackResult, FeedBackResultModel>
        >();

        // DeleteEntityHandler<FeedBackResult, FeedBackResultModel>
        services.AddScoped<
            IRequestHandler<DeleteEntityCommand<FeedBackResult, FeedBackResultModel>, FeedBackResultModel>,
            DeleteEntityHandler<FeedBackResult, FeedBackResultModel>
        >();

        #endregion

        #region PrivacyPolicy
        // PrivacyPolicy / PrivacyPolicyModel

        services.AddScoped<
            IRequestHandler<GetAllEntitiesQuery<PrivacyPolicy, PrivacyPolicyModel>, IEnumerable<PrivacyPolicyModel>>,
            GetAllEntitiesHandler<PrivacyPolicy, PrivacyPolicyModel>
        >();

        services.AddScoped<
            IRequestHandler<GetActiveQuery<PrivacyPolicy, PrivacyPolicyModel>, IEnumerable<PrivacyPolicyModel>>,
            GetActiveHandler<PrivacyPolicy, PrivacyPolicyModel>
        >();

        services.AddScoped<
            IRequestHandler<GetAllWithCommaQuery<PrivacyPolicy, PrivacyPolicyModel, PrivacyPolicyFilterParams>, string>,
            GetAllWithCommaHandler<PrivacyPolicy, PrivacyPolicyModel, PrivacyPolicyFilterParams>
        >();

        services.AddScoped<
            IRequestHandler<GetEntityByIdQuery<PrivacyPolicy, PrivacyPolicyModel>, PrivacyPolicyModel>,
            GetEntityByIdHandler<PrivacyPolicy, PrivacyPolicyModel>
        >();

        services.AddScoped<
            IRequestHandler<GetPagedQuery<PrivacyPolicy, PrivacyPolicyModel>, PagedResult<PrivacyPolicyModel>>,
            GetPagedHandler<PrivacyPolicy, PrivacyPolicyModel>
        >();

        services.AddScoped<
            IRequestHandler<GetWithPagingSPQuery<PrivacyPolicy, PrivacyPolicyModel, PrivacyPolicyFilterParams>, string>,
            GetWithPagingSPHandler<PrivacyPolicy, PrivacyPolicyModel, PrivacyPolicyFilterParams>
        >();

        services.AddScoped<
            IRequestHandler<
                GetEntitiesWithPagingQuery<PrivacyPolicy, PrivacyPolicyModel, PrivacyPolicyFilterParams>,
                PaginatedResult<PrivacyPolicyModel>
            >,
            GetEntitiesWithPagingHandler<PrivacyPolicy, PrivacyPolicyModel, PrivacyPolicyFilterParams>
        >();

        services.AddScoped<
            IRequestHandler<LookupQuery<PrivacyPolicy, PrivacyPolicyModel>, IEnumerable<BaseLookupModel>>,
            LookupQueryHandler<PrivacyPolicy, PrivacyPolicyModel>
        >();

        services.AddScoped<
            IRequestHandler<CreateEntityCommand<PrivacyPolicy, PrivacyPolicyModel>, PrivacyPolicyModel>,
            CreateEntityHandler<PrivacyPolicy, PrivacyPolicyModel>
        >();

        services.AddScoped<
            IRequestHandler<UpdateEntityCommand<PrivacyPolicy, PrivacyPolicyModel>, PrivacyPolicyModel>,
            UpdateEntityHandler<PrivacyPolicy, PrivacyPolicyModel>
        >();

        services.AddScoped<
            IRequestHandler<DeleteEntityCommand<PrivacyPolicy, PrivacyPolicyModel>, PrivacyPolicyModel>,
            DeleteEntityHandler<PrivacyPolicy, PrivacyPolicyModel>
        >();
        #endregion

        #region Rating
        // Rate / RateModel

        services.AddScoped<
            IRequestHandler<GetAllEntitiesQuery<Rate, RateModel>, IEnumerable<RateModel>>,
            GetAllEntitiesHandler<Rate, RateModel>
        >();

        services.AddScoped<
            IRequestHandler<GetActiveQuery<Rate, RateModel>, IEnumerable<RateModel>>,
            GetActiveHandler<Rate, RateModel>
        >();

        services.AddScoped<
            IRequestHandler<GetAllWithCommaQuery<Rate, RateModel, RateFilterParams>, string>,
            GetAllWithCommaHandler<Rate, RateModel, RateFilterParams>
        >();

        services.AddScoped<
            IRequestHandler<GetEntityByIdQuery<Rate, RateModel>, RateModel>,
            GetEntityByIdHandler<Rate, RateModel>
        >();

        services.AddScoped<
            IRequestHandler<GetPagedQuery<Rate, RateModel>, PagedResult<RateModel>>,
            GetPagedHandler<Rate, RateModel>
        >();

        services.AddScoped<
            IRequestHandler<GetWithPagingSPQuery<Rate, RateModel, RateFilterParams>, string>,
            GetWithPagingSPHandler<Rate, RateModel, RateFilterParams>
        >();

        services.AddScoped<
            IRequestHandler<GetEntitiesWithPagingQuery<Rate, RateModel, RateFilterParams>, PaginatedResult<RateModel>>,
            GetEntitiesWithPagingHandler<Rate, RateModel, RateFilterParams>
        >();

        services.AddScoped<
            IRequestHandler<LookupQuery<Rate, RateModel>, IEnumerable<BaseLookupModel>>,
            LookupQueryHandler<Rate, RateModel>
        >();

        services.AddScoped<
            IRequestHandler<CreateEntityCommand<Rate, RateModel>, RateModel>,
            CreateEntityHandler<Rate, RateModel>
        >();

        services.AddScoped<
            IRequestHandler<UpdateEntityCommand<Rate, RateModel>, RateModel>,
            UpdateEntityHandler<Rate, RateModel>
        >();

        services.AddScoped<
            IRequestHandler<DeleteEntityCommand<Rate, RateModel>, RateModel>,
            DeleteEntityHandler<Rate, RateModel>
        >();

        #endregion

        #region Service
        // ServiceTable / ServiceModel

        services.AddScoped<
            IRequestHandler<GetAllEntitiesQuery<ServiceTable, ServiceModel>, IEnumerable<ServiceModel>>,
            GetAllEntitiesHandler<ServiceTable, ServiceModel>
        >();

        services.AddScoped<
            IRequestHandler<GetActiveQuery<ServiceTable, ServiceModel>, IEnumerable<ServiceModel>>,
            GetActiveHandler<ServiceTable, ServiceModel>
        >();

        services.AddScoped<
            IRequestHandler<GetAllWithCommaQuery<ServiceTable, ServiceModel, BaseFilterParams>, string>,
            GetAllWithCommaHandler<ServiceTable, ServiceModel, BaseFilterParams>
        >();

        services.AddScoped<
            IRequestHandler<GetEntityByIdQuery<ServiceTable, ServiceModel>, ServiceModel>,
            GetEntityByIdHandler<ServiceTable, ServiceModel>
        >();

        services.AddScoped<
            IRequestHandler<GetPagedQuery<ServiceTable, ServiceModel>, PagedResult<ServiceModel>>,
            GetPagedHandler<ServiceTable, ServiceModel>
        >();

        services.AddScoped<
            IRequestHandler<GetPagedQuery<LectureModification, LectureModification>, PagedResult<LectureModification>>,
            GetPagedHandler<LectureModification, LectureModification>
        >();

        services.AddScoped<
            IRequestHandler<GetWithPagingSPQuery<ServiceTable, ServiceModel, BaseFilterParams>, string>,
            GetWithPagingSPHandler<ServiceTable, ServiceModel, BaseFilterParams>
        >();

        services.AddScoped<
            IRequestHandler<
                GetEntitiesWithPagingQuery<ServiceTable, ServiceModel, BaseFilterParams>,
                PaginatedResult<ServiceModel>
            >,
            GetEntitiesWithPagingHandler<ServiceTable, ServiceModel, BaseFilterParams>
        >();

        services.AddScoped<
            IRequestHandler<LookupQuery<ServiceTable, ServiceModel>, IEnumerable<BaseLookupModel>>,
            LookupQueryHandler<ServiceTable, ServiceModel>
        >();

        services.AddScoped<
            IRequestHandler<CreateEntityCommand<ServiceTable, ServiceModel>, ServiceModel>,
            CreateEntityHandler<ServiceTable, ServiceModel>
        >();

        services.AddScoped<
            IRequestHandler<UpdateEntityCommand<ServiceTable, ServiceModel>, ServiceModel>,
            UpdateEntityHandler<ServiceTable, ServiceModel>
        >();

        services.AddScoped<
            IRequestHandler<DeleteEntityCommand<ServiceTable, ServiceModel>, ServiceModel>,
            DeleteEntityHandler<ServiceTable, ServiceModel>
        >();

        #region Internships

        services.AddScoped<
            IRequestHandler<GetDraftQuery<CreateInternshipModel>, CreateInternshipModel>,
            GetDraftQueryHandler<CreateInternshipModel>
        >();
        #endregion

        #endregion

        #region TermsAndConditions
        // TermsAndConditions / TermsAndConditionsModel

        services.AddScoped<
            IRequestHandler<
                GetAllEntitiesQuery<TermsAndConditions, TermsAndConditionsModel>,
                IEnumerable<TermsAndConditionsModel>
            >,
            GetAllEntitiesHandler<TermsAndConditions, TermsAndConditionsModel>
        >();

        services.AddScoped<
            IRequestHandler<
                GetActiveQuery<TermsAndConditions, TermsAndConditionsModel>,
                IEnumerable<TermsAndConditionsModel>
            >,
            GetActiveHandler<TermsAndConditions, TermsAndConditionsModel>
        >();

        services.AddScoped<
            IRequestHandler<
                GetAllWithCommaQuery<TermsAndConditions, TermsAndConditionsModel, TermsAndConditionsFilterParams>,
                string
            >,
            GetAllWithCommaHandler<TermsAndConditions, TermsAndConditionsModel, TermsAndConditionsFilterParams>
        >();

        services.AddScoped<
            IRequestHandler<GetEntityByIdQuery<TermsAndConditions, TermsAndConditionsModel>, TermsAndConditionsModel>,
            GetEntityByIdHandler<TermsAndConditions, TermsAndConditionsModel>
        >();

        services.AddScoped<
            IRequestHandler<
                GetPagedQuery<TermsAndConditions, TermsAndConditionsModel>,
                PagedResult<TermsAndConditionsModel>
            >,
            GetPagedHandler<TermsAndConditions, TermsAndConditionsModel>
        >();

        services.AddScoped<
            IRequestHandler<
                GetWithPagingSPQuery<TermsAndConditions, TermsAndConditionsModel, TermsAndConditionsFilterParams>,
                string
            >,
            GetWithPagingSPHandler<TermsAndConditions, TermsAndConditionsModel, TermsAndConditionsFilterParams>
        >();

        services.AddScoped<
            IRequestHandler<
                GetEntitiesWithPagingQuery<TermsAndConditions, TermsAndConditionsModel, TermsAndConditionsFilterParams>,
                PaginatedResult<TermsAndConditionsModel>
            >,
            GetEntitiesWithPagingHandler<TermsAndConditions, TermsAndConditionsModel, TermsAndConditionsFilterParams>
        >();

        services.AddScoped<
            IRequestHandler<LookupQuery<TermsAndConditions, TermsAndConditionsModel>, IEnumerable<BaseLookupModel>>,
            LookupQueryHandler<TermsAndConditions, TermsAndConditionsModel>
        >();

        services.AddScoped<
            IRequestHandler<CreateEntityCommand<TermsAndConditions, TermsAndConditionsModel>, TermsAndConditionsModel>,
            CreateEntityHandler<TermsAndConditions, TermsAndConditionsModel>
        >();

        services.AddScoped<
            IRequestHandler<UpdateEntityCommand<TermsAndConditions, TermsAndConditionsModel>, TermsAndConditionsModel>,
            UpdateEntityHandler<TermsAndConditions, TermsAndConditionsModel>
        >();

        services.AddScoped<
            IRequestHandler<DeleteEntityCommand<TermsAndConditions, TermsAndConditionsModel>, TermsAndConditionsModel>,
            DeleteEntityHandler<TermsAndConditions, TermsAndConditionsModel>
        >();

        #endregion

        #region EntityType
        // EntityType / EntityTypeModel

        services.AddScoped<
            IRequestHandler<GetAllEntitiesQuery<EntityType, EntityTypeModel>, IEnumerable<EntityTypeModel>>,
            GetAllEntitiesHandler<EntityType, EntityTypeModel>
        >();

        services.AddScoped<
            IRequestHandler<GetActiveQuery<EntityType, EntityTypeModel>, IEnumerable<EntityTypeModel>>,
            GetActiveHandler<EntityType, EntityTypeModel>
        >();

        services.AddScoped<
            IRequestHandler<GetAllWithCommaQuery<EntityType, EntityTypeModel, EntityTypeFilterParams>, string>,
            GetAllWithCommaHandler<EntityType, EntityTypeModel, EntityTypeFilterParams>
        >();

        services.AddScoped<
            IRequestHandler<GetEntityByIdQuery<EntityType, EntityTypeModel>, EntityTypeModel>,
            GetEntityByIdHandler<EntityType, EntityTypeModel>
        >();

        services.AddScoped<
            IRequestHandler<GetPagedQuery<EntityType, EntityTypeModel>, PagedResult<EntityTypeModel>>,
            GetPagedHandler<EntityType, EntityTypeModel>
        >();

        services.AddScoped<
            IRequestHandler<GetWithPagingSPQuery<EntityType, EntityTypeModel, EntityTypeFilterParams>, string>,
            GetWithPagingSPHandler<EntityType, EntityTypeModel, EntityTypeFilterParams>
        >();

        services.AddScoped<
            IRequestHandler<
                GetEntitiesWithPagingQuery<EntityType, EntityTypeModel, EntityTypeFilterParams>,
                PaginatedResult<EntityTypeModel>
            >,
            GetEntitiesWithPagingHandler<EntityType, EntityTypeModel, EntityTypeFilterParams>
        >();

        services.AddScoped<
            IRequestHandler<LookupQuery<EntityType, EntityTypeModel>, IEnumerable<BaseLookupModel>>,
            LookupQueryHandler<EntityType, EntityTypeModel>
        >();

        services.AddScoped<
            IRequestHandler<CreateEntityCommand<EntityType, EntityTypeModel>, EntityTypeModel>,
            CreateEntityHandler<EntityType, EntityTypeModel>
        >();

        services.AddScoped<
            IRequestHandler<UpdateEntityCommand<EntityType, EntityTypeModel>, EntityTypeModel>,
            UpdateEntityHandler<EntityType, EntityTypeModel>
        >();

        services.AddScoped<
            IRequestHandler<DeleteEntityCommand<EntityType, EntityTypeModel>, EntityTypeModel>,
            DeleteEntityHandler<EntityType, EntityTypeModel>
        >();

        #endregion

        #region EnumValues
        // EnumValue / EnumValueModel

        services.AddScoped<
            IRequestHandler<GetAllEntitiesQuery<EnumValue, EnumValueModel>, IEnumerable<EnumValueModel>>,
            GetAllEntitiesHandler<EnumValue, EnumValueModel>
        >();

        services.AddScoped<
            IRequestHandler<GetActiveQuery<EnumValue, EnumValueModel>, IEnumerable<EnumValueModel>>,
            GetActiveHandler<EnumValue, EnumValueModel>
        >();

        services.AddScoped<
            IRequestHandler<GetAllWithCommaQuery<EnumValue, EnumValueModel, BaseFilterParams>, string>,
            GetAllWithCommaHandler<EnumValue, EnumValueModel, BaseFilterParams>
        >();

        services.AddScoped<
            IRequestHandler<GetEntityByIdQuery<EnumValue, EnumValueModel>, EnumValueModel>,
            GetEntityByIdHandler<EnumValue, EnumValueModel>
        >();

        services.AddScoped<
            IRequestHandler<GetPagedQuery<EnumValue, EnumValueModel>, PagedResult<EnumValueModel>>,
            GetPagedHandler<EnumValue, EnumValueModel>
        >();

        services.AddScoped<
            IRequestHandler<GetWithPagingSPQuery<EnumValue, EnumValueModel, BaseFilterParams>, string>,
            GetWithPagingSPHandler<EnumValue, EnumValueModel, BaseFilterParams>
        >();

        services.AddScoped<
            IRequestHandler<
                GetEntitiesWithPagingQuery<EnumValue, EnumValueModel, BaseFilterParams>,
                PaginatedResult<EnumValueModel>
            >,
            GetEntitiesWithPagingHandler<EnumValue, EnumValueModel, BaseFilterParams>
        >();

        services.AddScoped<
            IRequestHandler<LookupQuery<EnumValue, EnumValueModel>, IEnumerable<BaseLookupModel>>,
            LookupQueryHandler<EnumValue, EnumValueModel>
        >();

        services.AddScoped<
            IRequestHandler<CreateEntityCommand<EnumValue, EnumValueModel>, EnumValueModel>,
            CreateEntityHandler<EnumValue, EnumValueModel>
        >();

        services.AddScoped<
            IRequestHandler<UpdateEntityCommand<EnumValue, EnumValueModel>, EnumValueModel>,
            UpdateEntityHandler<EnumValue, EnumValueModel>
        >();

        services.AddScoped<
            IRequestHandler<DeleteEntityCommand<EnumValue, EnumValueModel>, EnumValueModel>,
            DeleteEntityHandler<EnumValue, EnumValueModel>
        >();

        #endregion

        #region MailTemplate
        // MailTemplate / MailTemplateModel

        services.AddScoped<
            IRequestHandler<GetAllEntitiesQuery<MailTemplate, MailTemplateModel>, IEnumerable<MailTemplateModel>>,
            GetAllEntitiesHandler<MailTemplate, MailTemplateModel>
        >();

        services.AddScoped<
            IRequestHandler<GetActiveQuery<MailTemplate, MailTemplateModel>, IEnumerable<MailTemplateModel>>,
            GetActiveHandler<MailTemplate, MailTemplateModel>
        >();

        services.AddScoped<
            IRequestHandler<GetAllWithCommaQuery<MailTemplate, MailTemplateModel, MailTemplateFilterParam>, string>,
            GetAllWithCommaHandler<MailTemplate, MailTemplateModel, MailTemplateFilterParam>
        >();

        services.AddScoped<
            IRequestHandler<GetEntityByIdQuery<MailTemplate, MailTemplateModel>, MailTemplateModel>,
            GetEntityByIdHandler<MailTemplate, MailTemplateModel>
        >();

        services.AddScoped<
            IRequestHandler<GetPagedQuery<MailTemplate, MailTemplateModel>, PagedResult<MailTemplateModel>>,
            GetPagedHandler<MailTemplate, MailTemplateModel>
        >();

        services.AddScoped<
            IRequestHandler<GetWithPagingSPQuery<MailTemplate, MailTemplateModel, MailTemplateFilterParam>, string>,
            GetWithPagingSPHandler<MailTemplate, MailTemplateModel, MailTemplateFilterParam>
        >();

        services.AddScoped<
            IRequestHandler<
                GetEntitiesWithPagingQuery<MailTemplate, MailTemplateModel, MailTemplateFilterParam>,
                PaginatedResult<MailTemplateModel>
            >,
            GetEntitiesWithPagingHandler<MailTemplate, MailTemplateModel, MailTemplateFilterParam>
        >();

        services.AddScoped<
            IRequestHandler<LookupQuery<MailTemplate, MailTemplateModel>, IEnumerable<BaseLookupModel>>,
            LookupQueryHandler<MailTemplate, MailTemplateModel>
        >();

        services.AddScoped<
            IRequestHandler<CreateEntityCommand<MailTemplate, MailTemplateModel>, MailTemplateModel>,
            CreateEntityHandler<MailTemplate, MailTemplateModel>
        >();

        services.AddScoped<
            IRequestHandler<UpdateEntityCommand<MailTemplate, MailTemplateModel>, MailTemplateModel>,
            UpdateEntityHandler<MailTemplate, MailTemplateModel>
        >();

        services.AddScoped<
            IRequestHandler<DeleteEntityCommand<MailTemplate, MailTemplateModel>, MailTemplateModel>,
            DeleteEntityHandler<MailTemplate, MailTemplateModel>
        >();

        #endregion

        #region NonObjection
        // NonObjection / NonObjectionModel

        services.AddScoped<
            IRequestHandler<GetAllEntitiesQuery<NonObjection, NonObjectionModel>, IEnumerable<NonObjectionModel>>,
            GetAllEntitiesHandler<NonObjection, NonObjectionModel>
        >();

        services.AddScoped<
            IRequestHandler<GetActiveQuery<NonObjection, NonObjectionModel>, IEnumerable<NonObjectionModel>>,
            GetActiveHandler<NonObjection, NonObjectionModel>
        >();

        services.AddScoped<
            IRequestHandler<GetAllWithCommaQuery<NonObjection, NonObjectionModel, NonObjectionFilterParam>, string>,
            GetAllWithCommaHandler<NonObjection, NonObjectionModel, NonObjectionFilterParam>
        >();

        services.AddScoped<
            IRequestHandler<GetEntityByIdQuery<NonObjection, NonObjectionModel>, NonObjectionModel>,
            GetEntityByIdHandler<NonObjection, NonObjectionModel>
        >();

        services.AddScoped<
            IRequestHandler<GetPagedQuery<NonObjection, NonObjectionModel>, PagedResult<NonObjectionModel>>,
            GetPagedHandler<NonObjection, NonObjectionModel>
        >();

        services.AddScoped<
            IRequestHandler<GetWithPagingSPQuery<NonObjection, NonObjectionModel, NonObjectionFilterParam>, string>,
            GetWithPagingSPHandler<NonObjection, NonObjectionModel, NonObjectionFilterParam>
        >();

        services.AddScoped<
            IRequestHandler<
                GetEntitiesWithPagingQuery<NonObjection, NonObjectionModel, NonObjectionFilterParam>,
                PaginatedResult<NonObjectionModel>
            >,
            GetEntitiesWithPagingHandler<NonObjection, NonObjectionModel, NonObjectionFilterParam>
        >();

        services.AddScoped<
            IRequestHandler<LookupQuery<NonObjection, NonObjectionModel>, IEnumerable<BaseLookupModel>>,
            LookupQueryHandler<NonObjection, NonObjectionModel>
        >();

        services.AddScoped<
            IRequestHandler<CreateEntityCommand<NonObjection, NonObjectionModel>, NonObjectionModel>,
            CreateEntityHandler<NonObjection, NonObjectionModel>
        >();

        services.AddScoped<
            IRequestHandler<UpdateEntityCommand<NonObjection, NonObjectionModel>, NonObjectionModel>,
            UpdateEntityHandler<NonObjection, NonObjectionModel>
        >();

        services.AddScoped<
            IRequestHandler<DeleteEntityCommand<NonObjection, NonObjectionModel>, NonObjectionModel>,
            DeleteEntityHandler<NonObjection, NonObjectionModel>
        >();

        #endregion

        #region SystemSettings
        // SystemSetting / SystemSettingModel

        services.AddScoped<
            IRequestHandler<GetAllEntitiesQuery<SystemSetting, SystemSettingModel>, IEnumerable<SystemSettingModel>>,
            GetAllEntitiesHandler<SystemSetting, SystemSettingModel>
        >();

        services.AddScoped<
            IRequestHandler<GetActiveQuery<SystemSetting, SystemSettingModel>, IEnumerable<SystemSettingModel>>,
            GetActiveHandler<SystemSetting, SystemSettingModel>
        >();

        services.AddScoped<
            IRequestHandler<GetAllWithCommaQuery<SystemSetting, SystemSettingModel, SystemSettingFilterParams>, string>,
            GetAllWithCommaHandler<SystemSetting, SystemSettingModel, SystemSettingFilterParams>
        >();

        services.AddScoped<
            IRequestHandler<GetEntityByIdQuery<SystemSetting, SystemSettingModel>, SystemSettingModel>,
            GetEntityByIdHandler<SystemSetting, SystemSettingModel>
        >();

        services.AddScoped<
            IRequestHandler<GetPagedQuery<SystemSetting, SystemSettingModel>, PagedResult<SystemSettingModel>>,
            GetPagedHandler<SystemSetting, SystemSettingModel>
        >();

        services.AddScoped<
            IRequestHandler<GetWithPagingSPQuery<SystemSetting, SystemSettingModel, SystemSettingFilterParams>, string>,
            GetWithPagingSPHandler<SystemSetting, SystemSettingModel, SystemSettingFilterParams>
        >();

        services.AddScoped<
            IRequestHandler<
                GetEntitiesWithPagingQuery<SystemSetting, SystemSettingModel, SystemSettingFilterParams>,
                PaginatedResult<SystemSettingModel>
            >,
            GetEntitiesWithPagingHandler<SystemSetting, SystemSettingModel, SystemSettingFilterParams>
        >();

        services.AddScoped<
            IRequestHandler<LookupQuery<SystemSetting, SystemSettingModel>, IEnumerable<BaseLookupModel>>,
            LookupQueryHandler<SystemSetting, SystemSettingModel>
        >();

        services.AddScoped<
            IRequestHandler<CreateEntityCommand<SystemSetting, SystemSettingModel>, SystemSettingModel>,
            CreateEntityHandler<SystemSetting, SystemSettingModel>
        >();

        services.AddScoped<
            IRequestHandler<UpdateEntityCommand<SystemSetting, SystemSettingModel>, SystemSettingModel>,
            UpdateEntityHandler<SystemSetting, SystemSettingModel>
        >();

        services.AddScoped<
            IRequestHandler<DeleteEntityCommand<SystemSetting, SystemSettingModel>, SystemSettingModel>,
            DeleteEntityHandler<SystemSetting, SystemSettingModel>
        >();

        #endregion

        #region Survey
        // Survey / SurveyModel
        services.AddScoped<
            IRequestHandler<GetAllEntitiesQuery<Survey, SurveyModel>, IEnumerable<SurveyModel>>,
            GetAllEntitiesHandler<Survey, SurveyModel>
        >();

        services.AddScoped<
            IRequestHandler<GetActiveQuery<Survey, SurveyModel>, IEnumerable<SurveyModel>>,
            GetActiveHandler<Survey, SurveyModel>
        >();

        services.AddScoped<
            IRequestHandler<GetAllWithCommaQuery<Survey, SurveyModel, SurveyFilterParam>, string>,
            GetAllWithCommaHandler<Survey, SurveyModel, SurveyFilterParam>
        >();

        services.AddScoped<
            IRequestHandler<GetEntityByIdQuery<Survey, SurveyModel>, SurveyModel>,
            GetEntityByIdHandler<Survey, SurveyModel>
        >();

        services.AddScoped<
            IRequestHandler<GetPagedQuery<Survey, SurveyModel>, PagedResult<SurveyModel>>,
            GetPagedHandler<Survey, SurveyModel>
        >();

        services.AddScoped<
            IRequestHandler<GetWithPagingSPQuery<Survey, SurveyModel, SurveyFilterParam>, string>,
            GetWithPagingSPHandler<Survey, SurveyModel, SurveyFilterParam>
        >();

        services.AddScoped<
            IRequestHandler<
                GetEntitiesWithPagingQuery<Survey, SurveyModel, SurveyFilterParam>,
                PaginatedResult<SurveyModel>
            >,
            GetEntitiesWithPagingHandler<Survey, SurveyModel, SurveyFilterParam>
        >();

        services.AddScoped<
            IRequestHandler<LookupQuery<Survey, SurveyModel>, IEnumerable<BaseLookupModel>>,
            LookupQueryHandler<Survey, SurveyModel>
        >();

        services.AddScoped<
            IRequestHandler<CreateEntityCommand<Survey, SurveyModel>, SurveyModel>,
            CreateEntityHandler<Survey, SurveyModel>
        >();

        services.AddScoped<
            IRequestHandler<UpdateEntityCommand<Survey, SurveyModel>, SurveyModel>,
            UpdateEntityHandler<Survey, SurveyModel>
        >();

        services.AddScoped<
            IRequestHandler<DeleteEntityCommand<Survey, SurveyModel>, SurveyModel>,
            DeleteEntityHandler<Survey, SurveyModel>
        >();

        #endregion

        #region SurveyQuestion
        // SurveyQuestion / SurveyQuestionModel

        services.AddScoped<
            IRequestHandler<GetAllEntitiesQuery<SurveyQuestion, SurveyQuestionModel>, IEnumerable<SurveyQuestionModel>>,
            GetAllEntitiesHandler<SurveyQuestion, SurveyQuestionModel>
        >();

        services.AddScoped<
            IRequestHandler<GetActiveQuery<SurveyQuestion, SurveyQuestionModel>, IEnumerable<SurveyQuestionModel>>,
            GetActiveHandler<SurveyQuestion, SurveyQuestionModel>
        >();

        services.AddScoped<
            IRequestHandler<
                GetAllWithCommaQuery<SurveyQuestion, SurveyQuestionModel, SurveyQuestionFilterParam>,
                string
            >,
            GetAllWithCommaHandler<SurveyQuestion, SurveyQuestionModel, SurveyQuestionFilterParam>
        >();

        services.AddScoped<
            IRequestHandler<GetEntityByIdQuery<SurveyQuestion, SurveyQuestionModel>, SurveyQuestionModel>,
            GetEntityByIdHandler<SurveyQuestion, SurveyQuestionModel>
        >();

        services.AddScoped<
            IRequestHandler<GetPagedQuery<SurveyQuestion, SurveyQuestionModel>, PagedResult<SurveyQuestionModel>>,
            GetPagedHandler<SurveyQuestion, SurveyQuestionModel>
        >();

        services.AddScoped<
            IRequestHandler<
                GetWithPagingSPQuery<SurveyQuestion, SurveyQuestionModel, SurveyQuestionFilterParam>,
                string
            >,
            GetWithPagingSPHandler<SurveyQuestion, SurveyQuestionModel, SurveyQuestionFilterParam>
        >();

        services.AddScoped<
            IRequestHandler<
                GetEntitiesWithPagingQuery<SurveyQuestion, SurveyQuestionModel, SurveyQuestionFilterParam>,
                PaginatedResult<SurveyQuestionModel>
            >,
            GetEntitiesWithPagingHandler<SurveyQuestion, SurveyQuestionModel, SurveyQuestionFilterParam>
        >();

        services.AddScoped<
            IRequestHandler<LookupQuery<SurveyQuestion, SurveyQuestionModel>, IEnumerable<BaseLookupModel>>,
            LookupQueryHandler<SurveyQuestion, SurveyQuestionModel>
        >();

        services.AddScoped<
            IRequestHandler<CreateEntityCommand<SurveyQuestion, SurveyQuestionModel>, SurveyQuestionModel>,
            CreateEntityHandler<SurveyQuestion, SurveyQuestionModel>
        >();

        services.AddScoped<
            IRequestHandler<UpdateEntityCommand<SurveyQuestion, SurveyQuestionModel>, SurveyQuestionModel>,
            UpdateEntityHandler<SurveyQuestion, SurveyQuestionModel>
        >();

        services.AddScoped<
            IRequestHandler<DeleteEntityCommand<SurveyQuestion, SurveyQuestionModel>, SurveyQuestionModel>,
            DeleteEntityHandler<SurveyQuestion, SurveyQuestionModel>
        >();

        #endregion

        #region Categories
        // Category / CategoryModel

        services.AddScoped<
            IRequestHandler<GetAllEntitiesQuery<Category, CategoryModel>, IEnumerable<CategoryModel>>,
            GetAllEntitiesHandler<Category, CategoryModel>
        >();

        services.AddScoped<
            IRequestHandler<GetActiveQuery<Category, CategoryModel>, IEnumerable<CategoryModel>>,
            GetActiveHandler<Category, CategoryModel>
        >();

        services.AddScoped<
            IRequestHandler<GetAllWithCommaQuery<Category, CategoryModel, CategoryFilterParams>, string>,
            GetAllWithCommaHandler<Category, CategoryModel, CategoryFilterParams>
        >();

        services.AddScoped<
            IRequestHandler<GetEntityByIdQuery<Category, CategoryModel>, CategoryModel>,
            GetEntityByIdHandler<Category, CategoryModel>
        >();

        services.AddScoped<
            IRequestHandler<GetPagedQuery<Category, CategoryModel>, PagedResult<CategoryModel>>,
            GetPagedHandler<Category, CategoryModel>
        >();

        services.AddScoped<
            IRequestHandler<GetWithPagingSPQuery<Category, CategoryModel, CategoryFilterParams>, string>,
            GetWithPagingSPHandler<Category, CategoryModel, CategoryFilterParams>
        >();

        services.AddScoped<
            IRequestHandler<
                GetEntitiesWithPagingQuery<Category, CategoryModel, CategoryFilterParams>,
                PaginatedResult<CategoryModel>
            >,
            GetEntitiesWithPagingHandler<Category, CategoryModel, CategoryFilterParams>
        >();

        services.AddScoped<
            IRequestHandler<LookupQuery<Category, CategoryModel>, IEnumerable<BaseLookupModel>>,
            LookupQueryHandler<Category, CategoryModel>
        >();

        services.AddScoped<
            IRequestHandler<CreateEntityCommand<Category, CategoryModel>, CategoryModel>,
            CreateEntityHandler<Category, CategoryModel>
        >();

        services.AddScoped<
            IRequestHandler<UpdateEntityCommand<Category, CategoryModel>, CategoryModel>,
            UpdateEntityHandler<Category, CategoryModel>
        >();

        services.AddScoped<
            IRequestHandler<DeleteEntityCommand<Category, CategoryModel>, CategoryModel>,
            DeleteEntityHandler<Category, CategoryModel>
        >();

        #endregion

        #region EconomicSections
        // EconomicSection / EconomicSectionModel

        services.AddScoped<
            IRequestHandler<
                GetAllEntitiesQuery<EconomicSection, EconomicSectionModel>,
                IEnumerable<EconomicSectionModel>
            >,
            GetAllEntitiesHandler<EconomicSection, EconomicSectionModel>
        >();

        services.AddScoped<
            IRequestHandler<GetActiveQuery<EconomicSection, EconomicSectionModel>, IEnumerable<EconomicSectionModel>>,
            GetActiveHandler<EconomicSection, EconomicSectionModel>
        >();

        services.AddScoped<
            IRequestHandler<
                GetAllWithCommaQuery<EconomicSection, EconomicSectionModel, EconomicSectionFilterParams>,
                string
            >,
            GetAllWithCommaHandler<EconomicSection, EconomicSectionModel, EconomicSectionFilterParams>
        >();

        services.AddScoped<
            IRequestHandler<GetEntityByIdQuery<EconomicSection, EconomicSectionModel>, EconomicSectionModel>,
            GetEntityByIdHandler<EconomicSection, EconomicSectionModel>
        >();

        services.AddScoped<
            IRequestHandler<GetPagedQuery<EconomicSection, EconomicSectionModel>, PagedResult<EconomicSectionModel>>,
            GetPagedHandler<EconomicSection, EconomicSectionModel>
        >();

        services.AddScoped<
            IRequestHandler<
                GetWithPagingSPQuery<EconomicSection, EconomicSectionModel, EconomicSectionFilterParams>,
                string
            >,
            GetWithPagingSPHandler<EconomicSection, EconomicSectionModel, EconomicSectionFilterParams>
        >();

        services.AddScoped<
            IRequestHandler<
                GetEntitiesWithPagingQuery<EconomicSection, EconomicSectionModel, EconomicSectionFilterParams>,
                PaginatedResult<EconomicSectionModel>
            >,
            GetEntitiesWithPagingHandler<EconomicSection, EconomicSectionModel, EconomicSectionFilterParams>
        >();

        services.AddScoped<
            IRequestHandler<LookupQuery<EconomicSection, EconomicSectionModel>, IEnumerable<BaseLookupModel>>,
            LookupQueryHandler<EconomicSection, EconomicSectionModel>
        >();

        services.AddScoped<
            IRequestHandler<CreateEntityCommand<EconomicSection, EconomicSectionModel>, EconomicSectionModel>,
            CreateEntityHandler<EconomicSection, EconomicSectionModel>
        >();

        services.AddScoped<
            IRequestHandler<UpdateEntityCommand<EconomicSection, EconomicSectionModel>, EconomicSectionModel>,
            UpdateEntityHandler<EconomicSection, EconomicSectionModel>
        >();

        services.AddScoped<
            IRequestHandler<DeleteEntityCommand<EconomicSection, EconomicSectionModel>, EconomicSectionModel>,
            DeleteEntityHandler<EconomicSection, EconomicSectionModel>
        >();

        #endregion

        #region Country

        services.AddScoped<
            IRequestHandler<GetAllEntitiesQuery<Country, CountryModel>, IEnumerable<CountryModel>>,
            GetAllEntitiesHandler<Country, CountryModel>
        >();

        #endregion

        #region UserProfile
        // UserProfile / UserProfileModel

        services.AddScoped<
            IRequestHandler<GetAllEntitiesQuery<UserProfile, UserProfileModel>, IEnumerable<UserProfileModel>>,
            GetAllEntitiesHandler<UserProfile, UserProfileModel>
        >();

        services.AddScoped<
            IRequestHandler<GetActiveQuery<UserProfile, UserProfileModel>, IEnumerable<UserProfileModel>>,
            GetActiveHandler<UserProfile, UserProfileModel>
        >();

        services.AddScoped<
            IRequestHandler<GetAllWithCommaQuery<UserProfile, UserProfileModel, UserProfileFilterParams>, string>,
            GetAllWithCommaHandler<UserProfile, UserProfileModel, UserProfileFilterParams>
        >();

        services.AddScoped<
            IRequestHandler<GetEntityByIdQuery<UserProfile, UserProfileModel>, UserProfileModel>,
            GetEntityByIdHandler<UserProfile, UserProfileModel>
        >();

        services.AddScoped<
            IRequestHandler<GetPagedQuery<UserProfile, UserProfileModel>, PagedResult<UserProfileModel>>,
            GetPagedHandler<UserProfile, UserProfileModel>
        >();

        services.AddScoped<
            IRequestHandler<GetWithPagingSPQuery<UserProfile, UserProfileModel, UserProfileFilterParams>, string>,
            GetWithPagingSPHandler<UserProfile, UserProfileModel, UserProfileFilterParams>
        >();

        services.AddScoped<
            IRequestHandler<
                GetEntitiesWithPagingQuery<UserProfile, UserProfileModel, UserProfileFilterParams>,
                PaginatedResult<UserProfileModel>
            >,
            GetEntitiesWithPagingHandler<UserProfile, UserProfileModel, UserProfileFilterParams>
        >();

        services.AddScoped<
            IRequestHandler<LookupQuery<UserProfile, UserProfileModel>, IEnumerable<BaseLookupModel>>,
            LookupQueryHandler<UserProfile, UserProfileModel>
        >();

        services.AddScoped<
            IRequestHandler<CreateEntityCommand<UserProfile, UserProfileModel>, UserProfileModel>,
            CreateEntityHandler<UserProfile, UserProfileModel>
        >();

        services.AddScoped<
            IRequestHandler<UpdateEntityCommand<UserProfile, UserProfileModel>, UserProfileModel>,
            UpdateEntityHandler<UserProfile, UserProfileModel>
        >();

        services.AddScoped<
            IRequestHandler<DeleteEntityCommand<UserProfile, UserProfileModel>, UserProfileModel>,
            DeleteEntityHandler<UserProfile, UserProfileModel>
        >();

        #endregion

        #region InternalUserProfile
        // InternalUserProfile / InternalUserProfileModel

        services.AddScoped<
            IRequestHandler<
                GetAllEntitiesQuery<InternalUserProfile, InternalUserProfileModel>,
                IEnumerable<InternalUserProfileModel>
            >,
            GetAllEntitiesHandler<InternalUserProfile, InternalUserProfileModel>
        >();

        services.AddScoped<
            IRequestHandler<
                GetActiveQuery<InternalUserProfile, InternalUserProfileModel>,
                IEnumerable<InternalUserProfileModel>
            >,
            GetActiveHandler<InternalUserProfile, InternalUserProfileModel>
        >();

        services.AddScoped<
            IRequestHandler<
                GetAllWithCommaQuery<InternalUserProfile, InternalUserProfileModel, InternalUserProfileFilterParams>,
                string
            >,
            GetAllWithCommaHandler<InternalUserProfile, InternalUserProfileModel, InternalUserProfileFilterParams>
        >();

        services.AddScoped<
            IRequestHandler<
                GetEntityByIdQuery<InternalUserProfile, InternalUserProfileModel>,
                InternalUserProfileModel
            >,
            GetEntityByIdHandler<InternalUserProfile, InternalUserProfileModel>
        >();

        services.AddScoped<
            IRequestHandler<
                GetPagedQuery<InternalUserProfile, InternalUserProfileModel>,
                PagedResult<InternalUserProfileModel>
            >,
            GetPagedHandler<InternalUserProfile, InternalUserProfileModel>
        >();

        services.AddScoped<
            IRequestHandler<
                GetWithPagingSPQuery<InternalUserProfile, InternalUserProfileModel, InternalUserProfileFilterParams>,
                string
            >,
            GetWithPagingSPHandler<InternalUserProfile, InternalUserProfileModel, InternalUserProfileFilterParams>
        >();

        services.AddScoped<
            IRequestHandler<
                GetEntitiesWithPagingQuery<
                    InternalUserProfile,
                    InternalUserProfileModel,
                    InternalUserProfileFilterParams
                >,
                PaginatedResult<InternalUserProfileModel>
            >,
            GetEntitiesWithPagingHandler<InternalUserProfile, InternalUserProfileModel, InternalUserProfileFilterParams>
        >();

        services.AddScoped<
            IRequestHandler<LookupQuery<InternalUserProfile, InternalUserProfileModel>, IEnumerable<BaseLookupModel>>,
            LookupQueryHandler<InternalUserProfile, InternalUserProfileModel>
        >();

        services.AddScoped<
            IRequestHandler<
                CreateEntityCommand<InternalUserProfile, InternalUserProfileModel>,
                InternalUserProfileModel
            >,
            CreateEntityHandler<InternalUserProfile, InternalUserProfileModel>
        >();

        services.AddScoped<
            IRequestHandler<
                UpdateEntityCommand<InternalUserProfile, InternalUserProfileModel>,
                InternalUserProfileModel
            >,
            UpdateEntityHandler<InternalUserProfile, InternalUserProfileModel>
        >();

        services.AddScoped<
            IRequestHandler<
                DeleteEntityCommand<InternalUserProfile, InternalUserProfileModel>,
                InternalUserProfileModel
            >,
            DeleteEntityHandler<InternalUserProfile, InternalUserProfileModel>
        >();

        #endregion

        #region UserRoles

        services.AddScoped<
            IRequestHandler<
                GetAllEntitiesQuery<ApplicationUser, applicationUserModel>,
                IEnumerable<applicationUserModel>
            >,
            GetAllEntitiesHandler<ApplicationUser, applicationUserModel>
        >();

        services.AddScoped<
            IRequestHandler<GetActiveQuery<ApplicationUser, applicationUserModel>, IEnumerable<applicationUserModel>>,
            GetActiveHandler<ApplicationUser, applicationUserModel>
        >();

        services.AddScoped<
            IRequestHandler<GetAllWithCommaQuery<ApplicationUser, applicationUserModel, UserRolesFilterParams>, string>,
            GetAllWithCommaHandler<ApplicationUser, applicationUserModel, UserRolesFilterParams>
        >();

        services.AddScoped<
            IRequestHandler<GetEntityByIdQuery<ApplicationUser, applicationUserModel>, applicationUserModel>,
            GetEntityByIdHandler<ApplicationUser, applicationUserModel>
        >();

        services.AddScoped<
            IRequestHandler<GetPagedQuery<ApplicationUser, applicationUserModel>, PagedResult<applicationUserModel>>,
            GetPagedHandler<ApplicationUser, applicationUserModel>
        >();

        services.AddScoped<
            IRequestHandler<GetWithPagingSPQuery<ApplicationUser, applicationUserModel, UserRolesFilterParams>, string>,
            GetWithPagingSPHandler<ApplicationUser, applicationUserModel, UserRolesFilterParams>
        >();

        services.AddScoped<
            IRequestHandler<
                GetEntitiesWithPagingQuery<ApplicationUser, applicationUserModel, UserRolesFilterParams>,
                PaginatedResult<applicationUserModel>
            >,
            GetEntitiesWithPagingHandler<ApplicationUser, applicationUserModel, UserRolesFilterParams>
        >();

        services.AddScoped<
            IRequestHandler<LookupQuery<ApplicationUser, applicationUserModel>, IEnumerable<BaseLookupModel>>,
            LookupQueryHandler<ApplicationUser, applicationUserModel>
        >();

        services.AddScoped<
            IRequestHandler<CreateEntityCommand<ApplicationUser, applicationUserModel>, applicationUserModel>,
            CreateEntityHandler<ApplicationUser, applicationUserModel>
        >();

        services.AddScoped<
            IRequestHandler<UpdateEntityCommand<ApplicationUser, applicationUserModel>, applicationUserModel>,
            UpdateEntityHandler<ApplicationUser, applicationUserModel>
        >();

        services.AddScoped<
            IRequestHandler<DeleteEntityCommand<ApplicationUser, applicationUserModel>, applicationUserModel>,
            DeleteEntityHandler<ApplicationUser, applicationUserModel>
        >();

        #endregion

        #region getPaged
        services.AddScoped<
            IRequestHandler<GetPagedQuery<Workshop, Workshop>, PagedResult<Workshop>>,
            GetPagedHandler<Workshop, Workshop>
        >();
        services.AddScoped<
            IRequestHandler<GetPagedQuery<Gathering, GatheringReadModel>, PagedResult<GatheringReadModel>>,
            GetPagedHandler<Gathering, GatheringReadModel>
        >();
        services.AddScoped<
            IRequestHandler<GetPagedQuery<Lecture, Lecture>, PagedResult<Lecture>>,
            GetPagedHandler<Lecture, Lecture>
        >();

        services.AddScoped<
            IRequestHandler<GetDraftQuery<CreateLectureModel>, CreateLectureModel>,
            GetDraftQueryHandler<CreateLectureModel>
        >();

        services.AddScoped<
            IRequestHandler<GetDraftQuery<CreateGatheringModel>, CreateGatheringModel>,
            GetDraftQueryHandler<CreateGatheringModel>
        >();
        services.AddScoped<
            IRequestHandler<UpdateEntityCommand<Workshop, CreateWorkshopModel>, CreateWorkshopModel>,
            UpdateEntityHandler<Workshop, CreateWorkshopModel>
        >();

        services.AddScoped<
            IRequestHandler<
                GetPagedQuery<WorkshopModification, WorkshopModification>,
                PagedResult<WorkshopModification>
            >,
            GetPagedHandler<WorkshopModification, WorkshopModification>
        >();

        services.AddScoped<
            IRequestHandler<
                GetPagedQuery<InternshipModification, InternshipModification>,
                PagedResult<InternshipModification>
            >,
            GetPagedHandler<InternshipModification, InternshipModification>
        >();
        services.AddScoped<
            IRequestHandler<GetPagedQuery<CancellationRequest, CancellationRequest>, PagedResult<CancellationRequest>>,
            GetPagedHandler<CancellationRequest, CancellationRequest>
        >();
        services.AddScoped<
            IRequestHandler<
                UpdateEntityCommand<WorkshopModification, CreateWorkshopModificationModel>,
                CreateWorkshopModificationModel
            >,
            UpdateEntityHandler<WorkshopModification, CreateWorkshopModificationModel>
        >();

        services.AddScoped<
            IRequestHandler<
                UpdateEntityCommand<WorkshopModification, CreateWorkshopModificationModel>,
                CreateWorkshopModificationModel
            >,
            UpdateEntityHandler<WorkshopModification, CreateWorkshopModificationModel>
        >();

        services.AddScoped<
            IRequestHandler<
                GetAllEntitiesQuery<WorkshopModification, CreateWorkshopModificationModel>,
                IEnumerable<CreateWorkshopModificationModel>
            >,
            GetAllEntitiesHandler<WorkshopModification, CreateWorkshopModificationModel>
        >();

        services.AddScoped<
            IRequestHandler<
                UpdateEntityCommand<InternshipModification, CreateInternshipModificationModel>,
                CreateInternshipModificationModel
            >,
            UpdateEntityHandler<InternshipModification, CreateInternshipModificationModel>
        >();

        services.AddScoped<
            IRequestHandler<
                GetPagedQuery<GatheringModification, GatheringModification>,
                PagedResult<GatheringModification>
            >,
            GetPagedHandler<GatheringModification, GatheringModification>
        >();

        services.AddScoped<
            IRequestHandler<
                UpdateEntityCommand<GatheringModification, CreateGatheringModificationModel>,
                CreateGatheringModificationModel
            >,
            UpdateEntityHandler<GatheringModification, CreateGatheringModificationModel>
        >();

        #endregion

        #region ClassificationGroup

        services.AddScoped<
            IRequestHandler<
                GetEntityByIdQuery<ClassificationGroup, ClassificationGroupModel>,
                ClassificationGroupModel
            >,
            GetEntityByIdHandler<ClassificationGroup, ClassificationGroupModel>
        >();

        services.AddScoped<
            IRequestHandler<
                GetEntitiesWithPagingQuery<
                    ClassificationGroup,
                    ClassificationGroupModel,
                    CalssificationGroupFilterParamas
                >,
                PaginatedResult<ClassificationGroupModel>
            >,
            GetEntitiesWithPagingHandler<
                ClassificationGroup,
                ClassificationGroupModel,
                CalssificationGroupFilterParamas
            >
        >();

        services.AddScoped<
            IRequestHandler<
                CreateEntityCommand<ClassificationGroup, ClassificationGroupModel>,
                ClassificationGroupModel
            >,
            CreateEntityHandler<ClassificationGroup, ClassificationGroupModel>
        >();

        services.AddScoped<
            IRequestHandler<
                UpdateEntityCommand<ClassificationGroup, ClassificationGroupModel>,
                ClassificationGroupModel
            >,
            UpdateEntityHandler<ClassificationGroup, ClassificationGroupModel>
        >();

        services.AddScoped<
            IRequestHandler<
                GetAllEntitiesQuery<ClassificationGroup, ClassificationGroupModel>,
                IEnumerable<ClassificationGroupModel>
            >,
            GetAllEntitiesHandler<ClassificationGroup, ClassificationGroupModel>
        >();

        #endregion

        #region EventManager
        services.AddScoped<
            IRequestHandler<
                GetAllEntitiesQuery<EventManager, CreateOrUpdateEventManagerModel>,
                IEnumerable<CreateOrUpdateEventManagerModel>
            >,
            GetAllEntitiesHandler<EventManager, CreateOrUpdateEventManagerModel>
        >();

        services.AddScoped<
            IRequestHandler<
                GetAllEntitiesQuery<EventManager, CreateOrUpdateEventManagerModel>,
                IEnumerable<CreateOrUpdateEventManagerModel>
            >,
            GetAllEntitiesHandler<EventManager, CreateOrUpdateEventManagerModel>
        >();

        services.AddScoped<
            IRequestHandler<
                GetActiveQuery<EventManager, CreateOrUpdateEventManagerModel>,
                IEnumerable<CreateOrUpdateEventManagerModel>
            >,
            GetActiveHandler<EventManager, CreateOrUpdateEventManagerModel>
        >();

        services.AddScoped<
            IRequestHandler<
                GetAllWithCommaQuery<EventManager, CreateOrUpdateEventManagerModel, BaseFilterParams>,
                string
            >,
            GetAllWithCommaHandler<EventManager, CreateOrUpdateEventManagerModel, BaseFilterParams>
        >();

        services.AddScoped<
            IRequestHandler<
                GetEntityByIdQuery<EventManager, CreateOrUpdateEventManagerModel>,
                CreateOrUpdateEventManagerModel
            >,
            GetEntityByIdHandler<EventManager, CreateOrUpdateEventManagerModel>
        >();

        services.AddScoped<
            IRequestHandler<
                GetPagedQuery<EventManager, CreateOrUpdateEventManagerModel>,
                PagedResult<CreateOrUpdateEventManagerModel>
            >,
            GetPagedHandler<EventManager, CreateOrUpdateEventManagerModel>
        >();

        services.AddScoped<
            IRequestHandler<
                GetWithPagingSPQuery<EventManager, CreateOrUpdateEventManagerModel, BaseFilterParams>,
                string
            >,
            GetWithPagingSPHandler<EventManager, CreateOrUpdateEventManagerModel, BaseFilterParams>
        >();

        services.AddScoped<
            IRequestHandler<
                GetEntitiesWithPagingQuery<EventManager, CreateOrUpdateEventManagerModel, BaseFilterParams>,
                PaginatedResult<CreateOrUpdateEventManagerModel>
            >,
            GetEntitiesWithPagingHandler<EventManager, CreateOrUpdateEventManagerModel, BaseFilterParams>
        >();

        services.AddScoped<
            IRequestHandler<LookupQuery<EventManager, CreateOrUpdateEventManagerModel>, IEnumerable<BaseLookupModel>>,
            LookupQueryHandler<EventManager, CreateOrUpdateEventManagerModel>
        >();

        services.AddScoped<
            IRequestHandler<
                CreateEntityCommand<EventManager, CreateOrUpdateEventManagerModel>,
                CreateOrUpdateEventManagerModel
            >,
            CreateEntityHandler<EventManager, CreateOrUpdateEventManagerModel>
        >();

        services.AddScoped<
            IRequestHandler<
                UpdateEntityCommand<EventManager, CreateOrUpdateEventManagerModel>,
                CreateOrUpdateEventManagerModel
            >,
            UpdateEntityHandler<EventManager, CreateOrUpdateEventManagerModel>
        >();

        services.AddScoped<
            IRequestHandler<
                DeleteEntityCommand<EventManager, CreateOrUpdateEventManagerModel>,
                CreateOrUpdateEventManagerModel
            >,
            DeleteEntityHandler<EventManager, CreateOrUpdateEventManagerModel>
        >();

        services.AddScoped<
            IRequestHandler<
                GetEntitiesWithPagingQuery<ApplicationRole, RoleModel, RoleFilterParams>,
                PaginatedResult<RoleModel>
            >,
            GetEntitiesWithPagingHandler<ApplicationRole, RoleModel, RoleFilterParams>
        >();

        services.AddScoped<
            IRequestHandler<
                UpdateEntityCommand<ApplicationInboxRequest, ApplicantInboxRequestModel>,
                ApplicantInboxRequestModel
            >,
            UpdateEntityHandler<ApplicationInboxRequest, ApplicantInboxRequestModel>
        >();

        #endregion

        #region NoteTemplate
        services.AddScoped<
            IRequestHandler<GetAllEntitiesQuery<NoteTemplate, NoteTemplateModel>, IEnumerable<NoteTemplateModel>>,
            GetAllEntitiesHandler<NoteTemplate, NoteTemplateModel>
        >();
        #endregion

        #region ApplicationInboxRequest
        services.AddScoped<
            IRequestHandler<
                GetAllEntitiesQuery<ApplicationInboxRequest, ApplicantInboxRequestModel>,
                IEnumerable<ApplicantInboxRequestModel>
            >,
            GetAllEntitiesHandler<ApplicationInboxRequest, ApplicantInboxRequestModel>
        >();
        #endregion
        #region Internships
        services.AddScoped<
            IRequestHandler<GetPagedQuery<Internship, InternshipReadModel>, PagedResult<InternshipReadModel>>,
            GetPagedHandler<Internship, InternshipReadModel>
        >();

        services.AddScoped<
            IRequestHandler<GetPagedQuery<Internship, Internship>, PagedResult<Internship>>,
            GetPagedHandler<Internship, Internship>
        >();
        #endregion

        #region Internships modification
        services.AddScoped<
            IRequestHandler<GetDraftQuery<CreateInternshipModificationModel>, CreateInternshipModificationModel>,
            GetDraftQueryHandler<CreateInternshipModificationModel>
        >();

        #endregion

        #region Informative

        services.AddScoped<
            IRequestHandler<GetDraftQuery<InformativeModel>, InformativeModel>,
            GetDraftQueryHandler<InformativeModel>
        >();

        services.AddScoped<
            IRequestHandler<GetDraftQuery<CreateWorkshopModel>, CreateWorkshopModel>,
            GetDraftQueryHandler<CreateWorkshopModel>
        >();

        services.AddScoped<
            IRequestHandler<GetDraftQuery<CreateCommercialModel>, CreateCommercialModel>,
            GetDraftQueryHandler<CreateCommercialModel>
        >();

        services.AddScoped<
            IRequestHandler<GetDraftQuery<CreateConferenceModel>, CreateConferenceModel>,
            GetDraftQueryHandler<CreateConferenceModel>
        >();
        services.AddScoped<
            IRequestHandler<GetDraftQuery<CreateForumModel>, CreateForumModel>,
            GetDraftQueryHandler<CreateForumModel>
        >();

        services.AddScoped<
            IRequestHandler<GetDraftQuery<CreateConsumptiveModel>, CreateConsumptiveModel>,
            GetDraftQueryHandler<CreateConsumptiveModel>
        >();

        services.AddScoped<
            IRequestHandler<GetDraftQuery<CreateAccompanyingCommercialModel>, CreateAccompanyingCommercialModel>,
            GetDraftQueryHandler<CreateAccompanyingCommercialModel>
        >();
        services.AddScoped<
            IRequestHandler<GetDraftQuery<CreateAccompanyingConsumptiveModel>, CreateAccompanyingConsumptiveModel>,
            GetDraftQueryHandler<CreateAccompanyingConsumptiveModel>
        >();
        services.AddScoped<
            IRequestHandler<GetDraftQuery<CreateSeminarModel>, CreateSeminarModel>,
            GetDraftQueryHandler<CreateSeminarModel>
        >();
        //services.AddScoped<
        //    IRequestHandler<GetInformativeByIdQuery<Informative, InformativeModel>, InformativeModel>,
        //    GetEntityByIdHandler<Informative, InformativeModel>
        //>();
        services.AddScoped<
            IRequestHandler<GetDraftQuery<ReplyMessageModel>, ReplyMessageModel>,
            GetDraftQueryHandler<ReplyMessageModel>
        >();
        #endregion

        #region SubEnumValues
        services.AddScoped<
            IRequestHandler<GetAllEntitiesQuery<SubEnumValue, SubEnumValueModel>, IEnumerable<SubEnumValueModel>>,
            GetAllEntitiesHandler<SubEnumValue, SubEnumValueModel>
        >();

        services.AddScoped<
            IRequestHandler<GetAllEntitiesQuery<SubEnumValue, SubEnumValueModel>, IEnumerable<SubEnumValueModel>>,
            GetAllEntitiesHandler<SubEnumValue, SubEnumValueModel>
        >();

        services.AddScoped<
            IRequestHandler<GetActiveQuery<SubEnumValue, SubEnumValueModel>, IEnumerable<SubEnumValueModel>>,
            GetActiveHandler<SubEnumValue, SubEnumValueModel>
        >();

        services.AddScoped<
            IRequestHandler<GetAllWithCommaQuery<SubEnumValue, SubEnumValueModel, BaseFilterParams>, string>,
            GetAllWithCommaHandler<SubEnumValue, SubEnumValueModel, BaseFilterParams>
        >();

        services.AddScoped<
            IRequestHandler<GetEntityByIdQuery<SubEnumValue, SubEnumValueModel>, SubEnumValueModel>,
            GetEntityByIdHandler<SubEnumValue, SubEnumValueModel>
        >();

        services.AddScoped<
            IRequestHandler<GetPagedQuery<SubEnumValue, SubEnumValueModel>, PagedResult<SubEnumValueModel>>,
            GetPagedHandler<SubEnumValue, SubEnumValueModel>
        >();

        services.AddScoped<
            IRequestHandler<GetWithPagingSPQuery<SubEnumValue, SubEnumValueModel, BaseFilterParams>, string>,
            GetWithPagingSPHandler<SubEnumValue, SubEnumValueModel, BaseFilterParams>
        >();

        services.AddScoped<
            IRequestHandler<
                GetEntitiesWithPagingQuery<SubEnumValue, SubEnumValueModel, BaseFilterParams>,
                PaginatedResult<SubEnumValueModel>
            >,
            GetEntitiesWithPagingHandler<SubEnumValue, SubEnumValueModel, BaseFilterParams>
        >();

        services.AddScoped<
            IRequestHandler<LookupQuery<SubEnumValue, SubEnumValueModel>, IEnumerable<BaseLookupModel>>,
            LookupQueryHandler<SubEnumValue, SubEnumValueModel>
        >();

        services.AddScoped<
            IRequestHandler<CreateEntityCommand<SubEnumValue, SubEnumValueModel>, SubEnumValueModel>,
            CreateEntityHandler<SubEnumValue, SubEnumValueModel>
        >();

        services.AddScoped<
            IRequestHandler<UpdateEntityCommand<SubEnumValue, SubEnumValueModel>, SubEnumValueModel>,
            UpdateEntityHandler<SubEnumValue, SubEnumValueModel>
        >();

        services.AddScoped<
            IRequestHandler<DeleteEntityCommand<SubEnumValue, SubEnumValueModel>, SubEnumValueModel>,
            DeleteEntityHandler<SubEnumValue, SubEnumValueModel>
        >();

        #endregion


        #region Polly
        services.AddScoped<ITahseelResiliencePolicy, TahseelResiliencePolicy>();
        #endregion
        return services;
    }
}
