using core.Extensions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Quartz;
using services.Modules.services.ApplicationInboxRequests.Events.RequestFeesPaid;
using services.Utilities;

namespace services.CronJobs.ApplicationInboxRequests.Jobs;

public sealed class ApplicationInboxRequestFeesPaidJob(IServiceScopeFactory serviceScopeFactory) : IJob
{
    public class ApplicationInboxRequestFeesPaidJobData
    {
        public string RequestNumber { get; set; }
        public double Fees { get; set; }
    }

    public async Task Execute(IJobExecutionContext context)
    {
        if (
            !context.JobDetail.JobDataMap.TryGetString(
                nameof(ApplicationInboxRequestFeesPaidJobData),
                out var jobDataJson
            )
        )
        {
            return;
        }

        await using var asyncScope = serviceScopeFactory.CreateAsyncScope();
        var mediator = asyncScope.ServiceProvider.GetRequiredService<IMediator>();
        var jobData = jobDataJson.Deserialize<ApplicationInboxRequestFeesPaidJobData>();
        await mediator.Publish(new ApplicationInboxRequestFeesPaidEvent(jobData.RequestNumber, jobData.Fees));
    }

    public static async Task StartTrigger(
        ISchedulerFactory schedulerFactory,
        ApplicationInboxRequestFeesPaidJobData jobData
    )
    {
        var scheduler = await schedulerFactory.GetScheduler();
        var jobKey = new JobKey(Guid.NewGuid().ToString());

        var jobDataMap = new JobDataMap
        {
            { nameof(ApplicationInboxRequestFeesPaidJobData), jobData.SerializeObject() },
        };

        var jobDetail = JobBuilder
            .Create<ApplicationInboxRequestFeesPaidJob>()
            .WithIdentity(jobKey)
            .UsingJobData(jobDataMap)
            .Build();

        var trigger = TriggerBuilder.Create().ForJob(jobKey).StartNow().Build();

        await scheduler.ScheduleJob(jobDetail, trigger);
    }
}
