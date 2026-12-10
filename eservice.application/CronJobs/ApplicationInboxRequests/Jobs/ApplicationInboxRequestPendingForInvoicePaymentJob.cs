using core.Extensions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Quartz;
using services.Modules.Payments.Invoices.Commands.CreateForApplicationInboxRequest;
using services.Modules.services.ApplicationInboxRequests.Events.RequestPendingForInvoicePayment;
using services.Utilities;

namespace services.CronJobs.ApplicationInboxRequests.Jobs;

public sealed class ApplicationInboxRequestPendingForInvoicePaymentJob(IServiceScopeFactory serviceScopeFactory) : IJob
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
        await mediator.Send(
            new CreateInvoiceApplicationInboxRequestCommand(
                jobData.RequestNumber,
                jobData.ServiceType,
                jobData.ProcessType,
                jobData.IsEventHeldOnSeparateDays,
                jobData.IsDateChanged,
                jobData.IsPlaceChanged
            )
        );
        await mediator.Publish(
            new ApplicationInboxRequestPendingForInvoicePaymentEvent
            {
                ActorUserId = jobData.ActorUserId,
                ApplicantUserId = jobData.ApplicantUserId,
                ExternalMessage = jobData.ExternalMessage,
                InternalMessage = jobData.InternalMessage,
                RequestNumber = jobData.RequestNumber,
                Role = jobData.Role,
                ServiceType = jobData.ServiceType,
            }
        );
    }

    public static async Task StartTrigger(ISchedulerFactory schedulerFactory, ApplicationInboxRequestJobData jobData)
    {
        var scheduler = await schedulerFactory.GetScheduler();
        var jobKey = new JobKey(Guid.NewGuid().ToString());

        var jobDataMap = new JobDataMap { { nameof(ApplicationInboxRequestJobData), jobData.SerializeObject() } };

        var jobDetail = JobBuilder
            .Create<ApplicationInboxRequestPendingForInvoicePaymentJob>()
            .WithIdentity(jobKey)
            .UsingJobData(jobDataMap)
            .Build();

        var trigger = TriggerBuilder.Create().ForJob(jobKey).StartNow().Build();

        await scheduler.ScheduleJob(jobDetail, trigger);
    }
}
