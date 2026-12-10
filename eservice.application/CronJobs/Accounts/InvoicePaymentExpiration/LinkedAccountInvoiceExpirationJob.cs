using core.Extensions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Quartz;
using services.Modules.Accounts.LinkedAccounts.Events.InvoiceExpired;
using services.Utilities;

namespace services.CronJobs.Accounts.InvoicePaymentExpiration;

public class LinkedAccountInvoiceExpirationJob(IServiceScopeFactory serviceScopeFactory) : IJob
{
    public async Task Execute(IJobExecutionContext context)
    {
        if (
            !context.JobDetail.JobDataMap.TryGetString(
                nameof(LinkedAccountInvoiceExpirationJobDate),
                out var jobDataJson
            )
        )
        {
            return;
        }
        await using var asyncScope = serviceScopeFactory.CreateAsyncScope();
        var mediator = asyncScope.ServiceProvider.GetRequiredService<IMediator>();
        var jobData = jobDataJson.Deserialize<LinkedAccountInvoiceExpirationJobDate>();
        await mediator.Publish(new LinkedAccountInvoiceExpiredEvent(jobData.InvoiceId));
    }

    public static async Task StartTrigger(
        ISchedulerFactory schedulerFactory,
        LinkedAccountInvoiceExpirationJobDate jobData
    )
    {
        var scheduler = await schedulerFactory.GetScheduler();
        var jobKey = new JobKey(Guid.NewGuid().ToString());

        var jobDataMap = new JobDataMap
        {
            { nameof(LinkedAccountInvoiceExpirationJobDate), jobData.SerializeObject() },
        };
        var jobDetail = JobBuilder
            .Create<LinkedAccountInvoiceExpirationJob>()
            .WithIdentity(jobKey)
            .UsingJobData(jobDataMap)
            .Build();

        var trigger = TriggerBuilder.Create().ForJob(jobKey).StartAt(DateTimeOffset.UtcNow.AddDays(7)).Build();
        await scheduler.ScheduleJob(jobDetail, trigger);
    }
}
