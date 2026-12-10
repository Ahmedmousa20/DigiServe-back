using core.Extensions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Quartz;
using services.Modules.services.ApplicationInboxRequests.Events.InvoiceExpired;
using services.Utilities;

namespace services.CronJobs.ApplicationInboxRequests.Jobs.InvoicePaymentExpiration;

public class ApplicationInboxRequestInvoiceExpirationJob(IServiceScopeFactory serviceScopeFactory) : IJob
{
    public async Task Execute(IJobExecutionContext context)
    {
        if (
            !context.JobDetail.JobDataMap.TryGetString(
                nameof(ApplicationInboxRequestInvoiceExpirationJobDate),
                out var jobDataJson
            )
        )
        {
            return;
        }
        await using var asyncScope = serviceScopeFactory.CreateAsyncScope();
        var mediator = asyncScope.ServiceProvider.GetRequiredService<IMediator>();
        var jobData = jobDataJson.Deserialize<ApplicationInboxRequestInvoiceExpirationJobDate>();
        await mediator.Publish(new ApplicationInboxRequestInvoiceExpiredEvent(jobData.InvoiceId));
    }

    public static async Task StartTrigger(
        ISchedulerFactory schedulerFactory,
        ApplicationInboxRequestInvoiceExpirationJobDate jobData
    )
    {
        var scheduler = await schedulerFactory.GetScheduler();
        var jobKey = new JobKey(Guid.NewGuid().ToString());

        var jobDataMap = new JobDataMap
        {
            { nameof(ApplicationInboxRequestInvoiceExpirationJobDate), jobData.SerializeObject() },
        };
        var jobDetail = JobBuilder
            .Create<ApplicationInboxRequestInvoiceExpirationJob>()
            .WithIdentity(jobKey)
            .UsingJobData(jobDataMap)
            .Build();

        var trigger = TriggerBuilder.Create().ForJob(jobKey).StartAt(DateTimeOffset.UtcNow.AddDays(7)).Build();
        await scheduler.ScheduleJob(jobDetail, trigger);
    }
}
