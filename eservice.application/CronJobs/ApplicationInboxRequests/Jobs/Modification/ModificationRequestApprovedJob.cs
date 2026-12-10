using core.Extensions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Quartz;
using services.Modules.services.ApplicationInboxRequests.Events.Notification;
using services.Modules.services.Exhbition.Commercials.Modification.Events.RequestApproved;
using services.Modules.services.Exhbition.Consumptives.Modification.Events.RequestApproved;
using services.Modules.services.Exhbition.Informatives.Modification.Events.RequestApproved;
using services.Modules.services.Meetings.Gatherings.Modification.Events.RequestApproved;
using services.Modules.services.Meetings.Lectures.Modification.Events.RequestApproved;
using services.Modules.services.Meetings.Workshops.Modification.Events.RequestApproved;
using services.Modules.services.Summits.AccompanyingCommercials.Modification.Events.RequestApproved;
using services.Modules.services.Summits.AccompanyingConsumptives.Modification.Events.RequestApproved;
using services.Modules.services.Summits.Conferences.Modification.Events.RequestApproved;
using services.Modules.services.Summits.Forums.Modification.Events.RequestApproved;
using services.Modules.services.Summits.Seminars.Modification.Events.RequestApproved;
using services.Utilities;
using static core.Enum.Enum;

namespace services.CronJobs.ApplicationInboxRequests.Modification;

public sealed class ModificationRequestApprovedJob(IServiceScopeFactory serviceScopeFactory) : IJob
{
    public async Task Execute(IJobExecutionContext context)
    {
        if (!context.JobDetail.JobDataMap.TryGetString(nameof(ApplicationInboxRequestJobData), out var jobDataJson))
        {
            return;
        }

        await using var asyncScope = serviceScopeFactory.CreateAsyncScope();
        var mediator = asyncScope.ServiceProvider.GetRequiredService<IMediator>();
        var jobData = jobDataJson.Deserialize<ApplicationInboxRequestJobData>();
        var notification = GetNotification(jobData);
        await mediator.Publish(notification, context.CancellationToken);
        await mediator.Publish(
            new NotificationAndLicenseModificationRequestApprovedEvent() { RequestNumber = jobData.RequestNumber },
            context.CancellationToken
        );
    }

    private INotification GetNotification(ApplicationInboxRequestJobData jobData)
    {
        switch (jobData.ServiceType)
        {
            case ServiceType.Workshop:
                return new WorkshopModificationRequestApprovedEvent
                {
                    RequestNumber = jobData.RequestNumber,
                    Role = jobData.Role,
                    ActorUserId = jobData.ActorUserId,
                    ApplicantUserId = jobData.ApplicantUserId,
                    ExternalMessage = jobData.ExternalMessage,
                    InternalMessage = jobData.InternalMessage,
                    ServiceType = jobData.ServiceType,
                };
            case ServiceType.Informative:
                return new InformativeModificationRequestApprovedEvent
                {
                    RequestNumber = jobData.RequestNumber,
                    Role = jobData.Role,
                    ActorUserId = jobData.ActorUserId,
                    ApplicantUserId = jobData.ApplicantUserId,
                    ExternalMessage = jobData.ExternalMessage,
                    InternalMessage = jobData.InternalMessage,
                    ServiceType = jobData.ServiceType,
                };
            case ServiceType.Internship:
                return new InternshipModificationRequestApprovedEvent
                {
                    RequestNumber = jobData.RequestNumber,
                    Role = jobData.Role,
                    ActorUserId = jobData.ActorUserId,
                    ApplicantUserId = jobData.ApplicantUserId,
                    ExternalMessage = jobData.ExternalMessage,
                    InternalMessage = jobData.InternalMessage,
                    ServiceType = jobData.ServiceType,
                };
            case ServiceType.Commercial:
                return new CommercialModificationRequestApprovedEvent
                {
                    RequestNumber = jobData.RequestNumber,
                    Role = jobData.Role,
                    ActorUserId = jobData.ActorUserId,
                    ApplicantUserId = jobData.ApplicantUserId,
                    ExternalMessage = jobData.ExternalMessage,
                    InternalMessage = jobData.InternalMessage,
                    ServiceType = jobData.ServiceType,
                };
            case ServiceType.Lecture:
                return new LectureModificationRequestApprovedEvent
                {
                    RequestNumber = jobData.RequestNumber,
                    Role = jobData.Role,
                    ActorUserId = jobData.ActorUserId,
                    ApplicantUserId = jobData.ApplicantUserId,
                    ExternalMessage = jobData.ExternalMessage,
                    InternalMessage = jobData.InternalMessage,
                    ServiceType = jobData.ServiceType,
                };

            case ServiceType.Gathering:
                return new GatheringModificationRequestApprovedEvent
                {
                    RequestNumber = jobData.RequestNumber,
                    Role = jobData.Role,
                    ActorUserId = jobData.ActorUserId,
                    ApplicantUserId = jobData.ApplicantUserId,
                    ExternalMessage = jobData.ExternalMessage,
                    InternalMessage = jobData.InternalMessage,
                    ServiceType = jobData.ServiceType,
                };
            case ServiceType.Consumptive:
                return new ConsumptiveModificationRequestApprovedEvent
                {
                    RequestNumber = jobData.RequestNumber,
                    Role = jobData.Role,
                    ActorUserId = jobData.ActorUserId,
                    ApplicantUserId = jobData.ApplicantUserId,
                    ExternalMessage = jobData.ExternalMessage,
                    InternalMessage = jobData.InternalMessage,
                    ServiceType = jobData.ServiceType,
                };
            case ServiceType.AccompanyingCommercial:
                return new AccompanyingCommercialModificationRequestApprovedEvent
                {
                    RequestNumber = jobData.RequestNumber,
                    Role = jobData.Role,
                    ActorUserId = jobData.ActorUserId,
                    ApplicantUserId = jobData.ApplicantUserId,
                    ExternalMessage = jobData.ExternalMessage,
                    InternalMessage = jobData.InternalMessage,
                    ServiceType = jobData.ServiceType,
                };
            case ServiceType.AccompanyingConsumptive:
                return new AccompanyingConsumptiveModificationRequestApprovedEvent
                {
                    RequestNumber = jobData.RequestNumber,
                    Role = jobData.Role,
                    ActorUserId = jobData.ActorUserId,
                    ApplicantUserId = jobData.ApplicantUserId,
                    ExternalMessage = jobData.ExternalMessage,
                    InternalMessage = jobData.InternalMessage,
                    ServiceType = jobData.ServiceType,
                };
            case ServiceType.Seminar:
                return new SeminarModificationRequestApprovedEvent
                {
                    RequestNumber = jobData.RequestNumber,
                    Role = jobData.Role,
                    ActorUserId = jobData.ActorUserId,
                    ApplicantUserId = jobData.ApplicantUserId,
                    ExternalMessage = jobData.ExternalMessage,
                    InternalMessage = jobData.InternalMessage,
                    ServiceType = jobData.ServiceType,
                };
            case ServiceType.Conference:
                return new ConferenceModificationRequestApprovedEvent
                {
                    RequestNumber = jobData.RequestNumber,
                    Role = jobData.Role,
                    ActorUserId = jobData.ActorUserId,
                    ApplicantUserId = jobData.ApplicantUserId,
                    ExternalMessage = jobData.ExternalMessage,
                    InternalMessage = jobData.InternalMessage,
                    ServiceType = jobData.ServiceType,
                };
            case ServiceType.Forum:
                return new ForumModificationRequestApprovedEvent
                {
                    RequestNumber = jobData.RequestNumber,
                    Role = jobData.Role,
                    ActorUserId = jobData.ActorUserId,
                    ApplicantUserId = jobData.ApplicantUserId,
                    ExternalMessage = jobData.ExternalMessage,
                    InternalMessage = jobData.InternalMessage,
                    ServiceType = jobData.ServiceType,
                };
            default:
                throw new NotImplementedException(
                    $"Notification for service type {jobData.ServiceType} is not implemented."
                );
        }
    }

    public static async Task StartTrigger(ISchedulerFactory schedulerFactory, ApplicationInboxRequestJobData jobData)
    {
        var scheduler = await schedulerFactory.GetScheduler();

        var jobKey = new JobKey(Guid.NewGuid().ToString());

        var jobDataMap = new JobDataMap { { nameof(ApplicationInboxRequestJobData), jobData.SerializeObject() } };

        var jobDetail = JobBuilder
            .Create<ModificationRequestApprovedJob>()
            .UsingJobData(jobDataMap)
            .WithIdentity(jobKey)
            .Build();

        var trigger = TriggerBuilder.Create().ForJob(jobKey).StartNow().Build();

        await scheduler.ScheduleJob(jobDetail, trigger);
    }
}
