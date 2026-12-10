using core.Extensions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Quartz;
using services.Modules.Payments.Invoices.Commands.GuaranteeForApplicationInboxRequest;
using services.Utilities;

namespace services.CronJobs.ApplicationInboxRequests.Jobs.GuaranteeInvoiceForLinkedAccount;

public sealed class GuaranteeInvoiceFromSaddadForApplicationInboxRequestJob(IServiceScopeFactory serviceScopeFactory)
    : IJob
{
    public async Task Execute(IJobExecutionContext context)
    {
        if (
            !context.JobDetail.JobDataMap.TryGetString(
                nameof(GuaranteeInvoiceFromSaddadForApplicationInboxRequestJobData),
                out var jobDataJson
            )
        )
        {
            return;
        }
        await using var asyncScope = serviceScopeFactory.CreateAsyncScope();
        var jobData = jobDataJson.Deserialize<GuaranteeInvoiceFromSaddadForApplicationInboxRequestJobData>();
        var mediator = asyncScope.ServiceProvider.GetRequiredService<IMediator>();
        await mediator.Send(
            new GuaranteeInvoiceFromSaddadForApplicationInboxRequestCommand(
                jobData.ApplicationInboxRequestId,
                jobData.InvoiceId
            )
        );
    }

    public static async Task StartTrigger(
        ISchedulerFactory schedulerFactory,
        GuaranteeInvoiceFromSaddadForApplicationInboxRequestJobData jobData
    )
    {
        var scheduler = await schedulerFactory.GetScheduler();
        var jobKey = new JobKey(Guid.NewGuid().ToString());

        var jobDataMap = new JobDataMap
        {
            { nameof(GuaranteeInvoiceFromSaddadForApplicationInboxRequestJobData), jobData.SerializeObject() },
        };

        var jobDetail = JobBuilder
            .Create<GuaranteeInvoiceFromSaddadForApplicationInboxRequestJob>()
            .WithIdentity(jobKey)
            .UsingJobData(jobDataMap)
            .Build();

        var trigger = TriggerBuilder.Create().ForJob(jobKey).StartNow().Build();

        await scheduler.ScheduleJob(jobDetail, trigger);
    }
}
