using core.Extensions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Quartz;
using services.Modules.Payments.Invoices.Commands.GuaranteeForLinkedAccount;
using services.Utilities;

namespace services.CronJobs.Accounts.PersistInvoiceForLinkedAccount;

public sealed class GuaranteeInvoiceFromSaddadForLinkedAccountJob(IServiceScopeFactory serviceScopeFactory) : IJob
{
    public async Task Execute(IJobExecutionContext context)
    {
        if (
            !context.JobDetail.JobDataMap.TryGetString(
                nameof(GuaranteeInvoiceFromSaddadForLinkedAccountJobData),
                out var jobDataJson
            )
        )
        {
            return;
        }
        await using var asyncScope = serviceScopeFactory.CreateAsyncScope();
        var jobData = jobDataJson.Deserialize<GuaranteeInvoiceFromSaddadForLinkedAccountJobData>();
        var mediator = asyncScope.ServiceProvider.GetRequiredService<IMediator>();
        await mediator.Send(
            new GuaranteeInvoiceFromSaddadForLinkedAccountCommand(jobData.LinkedAccoountId, jobData.InvoiceId)
        );
    }

    public static async Task StartTrigger(
        ISchedulerFactory schedulerFactory,
        GuaranteeInvoiceFromSaddadForLinkedAccountJobData jobData
    )
    {
        var scheduler = await schedulerFactory.GetScheduler();
        var jobKey = new JobKey(Guid.NewGuid().ToString());

        var jobDataMap = new JobDataMap
        {
            { nameof(GuaranteeInvoiceFromSaddadForLinkedAccountJobData), jobData.SerializeObject() },
        };

        var jobDetail = JobBuilder
            .Create<GuaranteeInvoiceFromSaddadForLinkedAccountJob>()
            .WithIdentity(jobKey)
            .UsingJobData(jobDataMap)
            .Build();

        var trigger = TriggerBuilder.Create().ForJob(jobKey).StartNow().Build();

        await scheduler.ScheduleJob(jobDetail, trigger);
    }
}
