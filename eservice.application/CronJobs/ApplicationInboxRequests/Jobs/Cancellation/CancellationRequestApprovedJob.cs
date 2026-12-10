using core.Extensions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Quartz;
using services.Modules.services.Cancellation.Events.CancellationRequestApproved;
using services.Utilities;

namespace services.CronJobs.ApplicationInboxRequests.Jobs.Cancellation;

public sealed class CancellationRequestApprovedJob(IServiceScopeFactory serviceScopeFactory) : IJob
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
    }

    private INotification GetNotification(ApplicationInboxRequestJobData jobData)
    {
        return new CancellationRequestApprovedEvent()
        {
            ActorUserId = jobData.ActorUserId,
            ApplicantUserId = jobData.ApplicantUserId,
            ExternalMessage = jobData.ExternalMessage,
            InternalMessage = jobData.InternalMessage,
            RequestNumber = jobData.RequestNumber,
            Role = jobData.Role,
            ServiceType = jobData.ServiceType,
        };
    }

    public static async Task StartTrigger(ISchedulerFactory schedulerFactory, ApplicationInboxRequestJobData jobData)
    {
        var scheduler = await schedulerFactory.GetScheduler();

        var jobKey = new JobKey(Guid.NewGuid().ToString());

        var jobDataMap = new JobDataMap { { nameof(ApplicationInboxRequestJobData), jobData.SerializeObject() } };

        var jobDetail = JobBuilder
            .Create<CancellationRequestApprovedJob>()
            .UsingJobData(jobDataMap)
            .WithIdentity(jobKey)
            .Build();

        var trigger = TriggerBuilder.Create().ForJob(jobKey).StartNow().Build();

        await scheduler.ScheduleJob(jobDetail, trigger);
    }
}
