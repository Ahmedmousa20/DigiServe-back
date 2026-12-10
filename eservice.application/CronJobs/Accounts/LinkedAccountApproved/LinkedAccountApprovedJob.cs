using core.Extensions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Quartz;
using services.Modules.Payments.Invoices.Commands.CreateForLinkedAccount;
using services.Utilities;

namespace services.CronJobs.Accounts.LinkedAccountApproved;

public sealed class LinkedAccountApprovedJob(IServiceScopeFactory serviceScopeFactory) : IJob
{
    public async Task Execute(IJobExecutionContext context)
    {
        if (!context.JobDetail.JobDataMap.TryGetString(nameof(LinkedAccountApprovedJobDate), out var jobDataJson))
        {
            return;
        }
        await using var asyncScope = serviceScopeFactory.CreateAsyncScope();
        var mediator = asyncScope.ServiceProvider.GetRequiredService<IMediator>();
        var jobData = jobDataJson.Deserialize<LinkedAccountApprovedJobDate>();
        await mediator.Send(new CreateInvoiceForLinkedAccountCommand(jobData.LinkedAccountId));
    }

    public static async Task StartTrigger(ISchedulerFactory schedulerFactory, LinkedAccountApprovedJobDate jobData)
    {
        var scheduler = await schedulerFactory.GetScheduler();
        var jobKey = new JobKey(Guid.NewGuid().ToString());

        var jobDataMap = new JobDataMap { { nameof(LinkedAccountApprovedJobDate), jobData.SerializeObject() } };

        var jobDetail = JobBuilder
            .Create<LinkedAccountApprovedJob>()
            .WithIdentity(jobKey)
            .UsingJobData(jobDataMap)
            .Build();

        var trigger = TriggerBuilder.Create().ForJob(jobKey).StartNow().Build();

        await scheduler.ScheduleJob(jobDetail, trigger);
    }
}
